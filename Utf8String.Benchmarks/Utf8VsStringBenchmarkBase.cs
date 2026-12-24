// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using System.Buffers;
using System.Text;
using BenchmarkDotNet.Attributes;
using YuuSaku.Text;

namespace Utf8String.Benchmarks;

/// <summary>
/// Shared fixture for the <c>Utf8String*</c> versus <see cref="string"/> benchmarks.
/// </summary>
/// <remarks>
/// Every operation is measured twice on exactly the same input:
/// <list type="bullet">
/// <item><description><c>*_String</c> - the <see cref="string"/> baseline declared here (<c>Baseline = true</c>).</description></item>
/// <item><description><c>*_Utf8</c> - the expansion-method counterpart declared in the derived class.</description></item>
/// </list>
/// Because the baseline lives on the base class, the three derived benchmarks
/// (<see cref="SpanVsStringBenchmarks"/>, <see cref="MemoryVsStringBenchmarks"/> and
/// <see cref="SequenceVsStringBenchmarks"/>) share one definition of "fair".
/// <para>
/// All text is materialised once in <see cref="Setup"/> as both UTF-16 and UTF-8, so no encode/decode
/// step is ever inside a measured method. Every benchmark returns a primitive (<see cref="int"/>,
/// <see cref="long"/> or <see cref="bool"/>) because <see cref="Utf8StringSpan"/> is a
/// <c>readonly ref struct</c> and cannot leave the method.
/// </para>
/// </remarks>
public abstract class Utf8VsStringBenchmarkBase
{
    /// <summary>Scenario profiles offered to <see cref="ParamsSourceAttribute"/>.</summary>
    public static Scenario[] Scenarios { get; } = Scenario.All;

    /// <summary>The text profile currently under test.</summary>
    [ParamsSource(nameof(Scenarios))]
    public Scenario Scenario { get; set; } = null!;

    private string _text = null!;
    private byte[] _utf8 = null!;
    private byte[] _separatorBytes = null!;
    private byte[] _needleBytes = null!;
    private byte[] _rareNeedleBytes = null!;
    private byte[] _prefixBytes = null!;
    private byte[] _suffixBytes = null!;
    private byte[] _oldBytes = null!;
    private byte[] _newBytes = null!;
    private byte[] _anyOfBytes = null!;
    private Utf8StringSequence _sequence;
    private Utf8StringMemory[] _prefixValues = null!;
    private Utf8StringMemory[] _suffixValues = null!;
    private Utf8SearchValues _anyUtf8Values = null!;
    private Utf8SearchValues _trimUtf8Values = null!;
    private SearchValues<char> _anyChars = null!;
    private SearchValues<char> _trimChars = null!;

    /// <summary>Prepares the UTF-16 and UTF-8 representations of the current <see cref="Scenario"/>.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _text = Scenario.Text;
        _utf8 = Encoding.UTF8.GetBytes(_text);
        _separatorBytes = Encoding.UTF8.GetBytes(Scenario.StringSeparator);
        _needleBytes = Encoding.UTF8.GetBytes(Scenario.Needle);
        _rareNeedleBytes = Encoding.UTF8.GetBytes(Scenario.RareNeedle);
        _prefixBytes = Encoding.UTF8.GetBytes(Scenario.Prefix);
        _suffixBytes = Encoding.UTF8.GetBytes(Scenario.Suffix);
        _oldBytes = Encoding.UTF8.GetBytes(Scenario.OldValue);
        _newBytes = Encoding.UTF8.GetBytes(Scenario.NewValue);
        _anyOfBytes = Encoding.UTF8.GetBytes(new string(Scenario.AnyOf));
        _prefixValues = ConvertAll(Scenario.Prefixes);
        _suffixValues = ConvertAll(Scenario.Suffixes);
        _sequence = new Utf8StringSequence(_utf8);
        _anyUtf8Values = new Utf8SearchValues(Scenario.AnyOf);
        _trimUtf8Values = new Utf8SearchValues(Scenario.TrimChars);
        _anyChars = SearchValues.Create(Scenario.AnyOf);
        _trimChars = SearchValues.Create(Scenario.TrimChars);
    }

    // ---------------------------------------------------------------------------------------------
    // Shared inputs. Both sides read the same logical value, just in their own representation.
    // ---------------------------------------------------------------------------------------------

    /// <summary>The text as UTF-16.</summary>
    protected string Text => _text;

    /// <summary>The text as a <see cref="Utf8StringSpan"/> view over the shared byte buffer.</summary>
    protected Utf8StringSpan Utf8Span => _utf8;

    /// <summary>The text as a <see cref="Utf8StringMemory"/>.</summary>
    protected Utf8StringMemory Utf8Memory => _utf8;

    /// <summary>The text as a <see cref="Utf8StringSequence"/>.</summary>
    protected Utf8StringSequence Utf8Sequence => _sequence;

    /// <summary>Single character separator, present many times.</summary>
    protected char CharSeparator => Scenario.CharSeparator;

    /// <summary>Character that is guaranteed to be absent.</summary>
    protected char RareChar => Scenario.RareChar;

    /// <summary>Characters for the <c>*Any</c> family.</summary>
    protected char[] AnyOf => Scenario.AnyOf;

    /// <summary>Characters for the <c>Trim*</c> family.</summary>
    protected char[] TrimChars => Scenario.TrimChars;

    /// <summary>UTF-8 encoding of <see cref="Scenario.AnyOf"/>.</summary>
    protected byte[] AnyOfBytes => _anyOfBytes;

    /// <summary>BCL search set for <see cref="Scenario.AnyOf"/>.</summary>
    protected SearchValues<char> AnyChars => _anyChars;

    /// <summary>Library search set for <see cref="Scenario.AnyOf"/>.</summary>
    protected Utf8SearchValues AnyUtf8Values => _anyUtf8Values;

    /// <summary>BCL search set for <see cref="Scenario.TrimChars"/>.</summary>
    protected SearchValues<char> TrimSearchValues => _trimChars;

    /// <summary>Library search set for <see cref="Scenario.TrimChars"/>.</summary>
    protected Utf8SearchValues TrimUtf8Values => _trimUtf8Values;

    /// <summary>Mid-text substring as UTF-16.</summary>
    protected string Needle => Scenario.Needle;

    /// <summary>Mid-text substring as UTF-8.</summary>
    protected Utf8StringMemory NeedleMemory => _needleBytes;

    /// <summary>Absent substring as UTF-16.</summary>
    protected string RareNeedle => Scenario.RareNeedle;

    /// <summary>Absent substring as UTF-8.</summary>
    protected Utf8StringMemory RareNeedleMemory => _rareNeedleBytes;

    /// <summary>Matching prefix as UTF-16.</summary>
    protected string Prefix => Scenario.Prefix;

    /// <summary>Matching prefix as UTF-8.</summary>
    protected Utf8StringMemory PrefixMemory => _prefixBytes;

    /// <summary>Matching prefix as a <see cref="Utf8StringSpan"/>.</summary>
    protected Utf8StringSpan PrefixSpan => _prefixBytes;

    /// <summary>Matching suffix as UTF-16.</summary>
    protected string Suffix => Scenario.Suffix;

    /// <summary>Matching suffix as UTF-8.</summary>
    protected Utf8StringMemory SuffixMemory => _suffixBytes;

    /// <summary>Matching suffix as a <see cref="Utf8StringSpan"/>.</summary>
    protected Utf8StringSpan SuffixSpan => _suffixBytes;

    /// <summary>Candidate prefixes as UTF-16.</summary>
    protected string[] Prefixes => Scenario.Prefixes;

    /// <summary>Candidate prefixes as UTF-8.</summary>
    protected Utf8StringMemory[] PrefixValues => _prefixValues;

    /// <summary>Candidate suffixes as UTF-16.</summary>
    protected string[] Suffixes => Scenario.Suffixes;

    /// <summary>Candidate suffixes as UTF-8.</summary>
    protected Utf8StringMemory[] SuffixValues => _suffixValues;

    /// <summary>Multi-character separator as UTF-16.</summary>
    protected string StringSeparator => Scenario.StringSeparator;

    /// <summary>Multi-character separator as UTF-8.</summary>
    protected Utf8StringMemory StringSeparatorMemory => _separatorBytes;

    /// <summary>Multi-character separator as a <see cref="Utf8StringSpan"/>.</summary>
    protected Utf8StringSpan StringSeparatorSpan => _separatorBytes;

    /// <summary>Replaced value.</summary>
    protected string OldValue => Scenario.OldValue;

    /// <summary>Replacement value.</summary>
    protected string NewValue => Scenario.NewValue;

    /// <summary>Replaced value as a <see cref="Utf8StringSpan"/>.</summary>
    protected Utf8StringSpan OldSpan => _oldBytes;

    /// <summary>Replacement value as a <see cref="Utf8StringSpan"/>.</summary>
    protected Utf8StringSpan NewSpan => _newBytes;

    /// <summary>Pad target for <see cref="string"/>: 64 UTF-16 units beyond the text.</summary>
    protected int PadWidthText => _text.Length + 64;

    /// <summary>Pad target for the library: 64 bytes beyond the text.</summary>
    protected int PadWidthUtf8 => _utf8.Length + 64;

    /// <summary>Converts each string to its UTF-8 bytes wrapped in a <see cref="Utf8StringMemory"/>.</summary>
    protected static Utf8StringMemory[] ConvertAll(string[] values)
    {
        Utf8StringMemory[] result = new Utf8StringMemory[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            result[i] = Encoding.UTF8.GetBytes(values[i]);
        }

        return result;
    }

    // ---------------------------------------------------------------------------------------------
    // string baselines
    // ---------------------------------------------------------------------------------------------

    #region Search

    /// <summary>Baseline: <see cref="string.IndexOf(char)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfChar)]
    public int IndexOfChar_String() => Text.IndexOf(CharSeparator);

    /// <summary>Baseline: <see cref="string.LastIndexOf(char)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.LastIndexOfChar)]
    public int LastIndexOfChar_String() => Text.LastIndexOf(CharSeparator);

    /// <summary>Baseline: <see cref="string.IndexOfAny(char[])"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfAnyChar)]
    public int IndexOfAnyChar_String() => Text.IndexOfAny(AnyOf);

    /// <summary>Baseline: <see cref="string.LastIndexOfAny(char[])"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.LastIndexOfAnyChar)]
    public int LastIndexOfAnyChar_String() => Text.LastIndexOfAny(AnyOf);

    /// <summary>Baseline: <see cref="string.IndexOf(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfStringOrdinal)]
    public int IndexOfStringOrdinal_String() => Text.IndexOf(Needle, StringComparison.Ordinal);

    /// <summary>Baseline: <see cref="string.IndexOf(string, StringComparison)"/> with <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfStringCI)]
    public int IndexOfStringCI_String() => Text.IndexOf(Needle, StringComparison.OrdinalIgnoreCase);

    /// <summary>Baseline: <see cref="string.LastIndexOf(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.LastIndexOfStringOrdinal)]
    public int LastIndexOfStringOrdinal_String() => Text.LastIndexOf(Needle, StringComparison.Ordinal);

    /// <summary>Baseline: <see cref="string.LastIndexOf(string, StringComparison)"/> with <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.LastIndexOfStringCI)]
    public int LastIndexOfStringCI_String() => Text.LastIndexOf(Needle, StringComparison.OrdinalIgnoreCase);

    /// <summary>Baseline: a substring search that finds nothing and scans everything.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfStringMiss)]
    public int IndexOfStringMiss_String() => Text.IndexOf(RareNeedle, StringComparison.Ordinal);

    /// <summary>Baseline: a single-character search that finds nothing and scans everything.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IndexOfRareChar)]
    public int IndexOfRareChar_String() => Text.IndexOf(RareChar);

    /// <summary>Baseline: <see cref="string.Contains(char)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.ContainsChar)]
    public bool ContainsChar_String() => Text.Contains(CharSeparator);

    /// <summary>Baseline: <see cref="string.Contains(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.ContainsStringOrdinal)]
    public bool ContainsStringOrdinal_String() => Text.Contains(Needle, StringComparison.Ordinal);

    /// <summary>Baseline: <see cref="string.Contains(string, StringComparison)"/> with <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.ContainsStringCI)]
    public bool ContainsStringCI_String() => Text.Contains(Needle, StringComparison.OrdinalIgnoreCase);

    #endregion

    #region Affix

    /// <summary>Baseline: <see cref="string.StartsWith(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.StartsWithOrdinal)]
    public bool StartsWithOrdinal_String() => Text.StartsWith(Prefix, StringComparison.Ordinal);

    /// <summary>Baseline: <see cref="string.EndsWith(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.EndsWithOrdinal)]
    public bool EndsWithOrdinal_String() => Text.EndsWith(Suffix, StringComparison.Ordinal);

    /// <summary>Baseline: <see cref="string.StartsWith(string, StringComparison)"/> with <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.StartsWithCI)]
    public bool StartsWithCI_String() => Text.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase);

    /// <summary>Baseline: <see cref="string.EndsWith(string, StringComparison)"/> with <see cref="StringComparison.OrdinalIgnoreCase"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.EndsWithCI)]
    public bool EndsWithCI_String() => Text.EndsWith(Suffix, StringComparison.OrdinalIgnoreCase);

    /// <summary>Baseline: the idiomatic "starts with any of these" loop.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.StartsWithAny)]
    public bool StartsWithAny_String()
    {
        foreach (string value in Prefixes)
        {
            if (Text.StartsWith(value, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Baseline: the idiomatic "ends with any of these" loop.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.EndsWithAny)]
    public bool EndsWithAny_String()
    {
        foreach (string value in Suffixes)
        {
            if (Text.EndsWith(value, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Baseline: the idiomatic "which candidate matches the start" loop.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.StartsWithAnyIndex)]
    public int StartsWithAnyIndex_String()
    {
        for (int i = 0; i < Prefixes.Length; i++)
        {
            if (Text.StartsWith(Prefixes[i], StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Baseline: the idiomatic "which candidate matches the end" loop.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.EndsWithAnyIndex)]
    public int EndsWithAnyIndex_String()
    {
        for (int i = 0; i < Suffixes.Length; i++)
        {
            if (Text.EndsWith(Suffixes[i], StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Baseline: case-insensitive variant of <see cref="StartsWithAnyIndex_String"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.StartsWithAnyIndexCI)]
    public int StartsWithAnyIndexCI_String()
    {
        for (int i = 0; i < Prefixes.Length; i++)
        {
            if (Text.StartsWith(Prefixes[i], StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Baseline: strip a prefix without allocating.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimPrefix)]
    public int TrimPrefix_String() => Text.StartsWith(Prefix, StringComparison.Ordinal) ? Text.Length - Prefix.Length : Text.Length;

    /// <summary>Baseline: strip a suffix without allocating.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimSuffix)]
    public int TrimSuffix_String() => Text.EndsWith(Suffix, StringComparison.Ordinal) ? Text.Length - Suffix.Length : Text.Length;

    #endregion

    #region Trim

    /// <summary>Baseline: <see cref="string.Trim()"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.Trim)]
    public int Trim_String() => Text.Trim().Length;

    /// <summary>Baseline: <see cref="string.TrimStart()"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimStart)]
    public int TrimStart_String() => Text.TrimStart().Length;

    /// <summary>Baseline: <see cref="string.TrimEnd()"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimEnd)]
    public int TrimEnd_String() => Text.TrimEnd().Length;

    /// <summary>Baseline: <see cref="string.Trim(char[])"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimChars)]
    public int TrimChars_String() => Text.Trim(TrimChars).Length;

    /// <summary>
    /// Baseline: the <see cref="SearchValues{T}"/> trim written the way <see cref="string"/> exposes it
    /// (<see cref="string"/> itself has no <c>Trim(SearchValues&lt;char&gt;)</c> overload, so this is the
    /// zero-allocation span form that the UTF-8 side mirrors).
    /// </summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.TrimSearchValues)]
    public int TrimSearchValues_String()
    {
        ReadOnlySpan<char> span = Text;
        int start = span.IndexOfAnyExcept(TrimSearchValues);
        if (start < 0)
        {
            return 0;
        }

        int end = span.LastIndexOfAnyExcept(TrimSearchValues);
        return span[start..(end + 1)].Length;
    }

    #endregion

    #region Transform

    /// <summary>
    /// Baseline: <see cref="string.ToUpperInvariant()"/>.
    /// </summary>
    /// <remarks>
    /// The library counterpart is <c>AsciiToUpper</c>, which only folds ASCII and therefore does strictly
    /// less work than the BCL call. On the ASCII scenarios the two are equivalent; on the multi-byte
    /// scenario the BCL call is expected to lose for reasons that are not a raw throughput difference.
    /// </remarks>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.AsciiToUpper)]
    public int AsciiToUpper_String() => Text.ToUpperInvariant().Length;

    /// <summary>Baseline: <see cref="string.ToLowerInvariant()"/>. See <see cref="AsciiToUpper_String"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.AsciiToLower)]
    public int AsciiToLower_String() => Text.ToLowerInvariant().Length;

    /// <summary>Baseline: <see cref="string.Replace(string, string)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.Replace)]
    public long Replace_String() => Text.Replace(OldValue, NewValue).Length;

    /// <summary>Baseline: <see cref="string.PadLeft(int)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.PadLeft)]
    public int PadLeft_String() => Text.PadLeft(PadWidthText).Length;

    /// <summary>Baseline: <see cref="string.PadRight(int)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.PadRight)]
    public int PadRight_String() => Text.PadRight(PadWidthText).Length;

    #endregion

    #region Split

    /// <summary>
    /// Baseline: <see cref="string.Split(char, StringSplitOptions)"/> fully materialised and then enumerated.
    /// </summary>
    /// <remarks>
    /// <c>string.Split</c> always builds a <c>string[]</c>; the library split is lazy. Enumerating to a
    /// total is the closest idiomatic equivalent, but the baseline still pays the array plus one string per
    /// element. The <c>Allocated</c> column makes that gap explicit.
    /// </remarks>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.SplitChar)]
    public long SplitChar_String()
    {
        long total = 0;
        foreach (string part in Text.Split(CharSeparator))
        {
            total += part.Length;
        }

        return total;
    }

    /// <summary>Baseline: <see cref="string.Split(string, StringSplitOptions)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.SplitString)]
    public long SplitString_String()
    {
        long total = 0;
        foreach (string part in Text.Split(StringSeparator, StringSplitOptions.None))
        {
            total += part.Length;
        }

        return total;
    }

    /// <summary>Baseline: <see cref="string.Split(char[])"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.SplitAny)]
    public long SplitAny_String()
    {
        long total = 0;
        foreach (string part in Text.Split(AnyOf))
        {
            total += part.Length;
        }

        return total;
    }

    /// <summary>
    /// Baseline: <see cref="MemoryExtensions.SplitAny(ReadOnlySpan{char}, SearchValues{char})"/>.
    /// Unlike <see cref="SplitAny_String"/> this allocates nothing, which is the honest counterpart of
    /// the lazy <c>Utf8String*SplitAnyEnumerable</c> on the other side.
    /// </summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.SplitAnySearchValues)]
    public long SplitAnySearchValues_String()
    {
        long total = 0;
        foreach (Range range in Text.AsSpan().SplitAny(AnyChars))
        {
            total += range.End.Value - range.Start.Value;
        }

        return total;
    }

    #endregion

    #region NullCheck

    /// <summary>Baseline: <see cref="string.IsNullOrEmpty(string)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IsNullOrEmpty)]
    public bool IsNullOrEmpty_String() => string.IsNullOrEmpty(Text);

    /// <summary>Baseline: <see cref="string.IsNullOrWhiteSpace(string)"/>.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory(Categories.IsNullOrWhiteSpace)]
    public bool IsNullOrWhiteSpace_String() => string.IsNullOrWhiteSpace(Text);

    #endregion
}

/// <summary>
/// Benchmark category names. Every operation gets its own category so that each BenchmarkDotNet
/// logical group (<c>params x job x category</c>) holds exactly one <c>Baseline = true</c> method;
/// a group with two baselines makes BenchmarkDotNet throw <c>TooManyBaselinesError</c>.
/// </summary>
/// <remarks>
/// The value is <c>"Family.Operation"</c>, so <c>--filter *Category=Search*</c> still selects a whole
/// family while <c>--filter *Category=*IndexOfChar*</c> selects a single operation.
/// </remarks>
public static class Categories
{
    #region Search

    /// <summary><c>IndexOf(char)</c>.</summary>
    public const string IndexOfChar = "Search.IndexOfChar";

    /// <summary><c>LastIndexOf(char)</c>.</summary>
    public const string LastIndexOfChar = "Search.LastIndexOfChar";

    /// <summary><c>IndexOfAny(char[])</c>.</summary>
    public const string IndexOfAnyChar = "Search.IndexOfAnyChar";

    /// <summary><c>LastIndexOfAny(char[])</c>.</summary>
    public const string LastIndexOfAnyChar = "Search.LastIndexOfAnyChar";

    /// <summary>Substring search, ordinal.</summary>
    public const string IndexOfStringOrdinal = "Search.IndexOfStringOrdinal";

    /// <summary>Substring search, case-insensitive.</summary>
    public const string IndexOfStringCI = "Search.IndexOfStringCI";

    /// <summary>Backward substring search, ordinal.</summary>
    public const string LastIndexOfStringOrdinal = "Search.LastIndexOfStringOrdinal";

    /// <summary>Backward substring search, case-insensitive.</summary>
    public const string LastIndexOfStringCI = "Search.LastIndexOfStringCI";

    /// <summary>Substring search that misses and scans the whole payload.</summary>
    public const string IndexOfStringMiss = "Search.IndexOfStringMiss";

    /// <summary>Character search that misses and scans the whole payload.</summary>
    public const string IndexOfRareChar = "Search.IndexOfRareChar";

    /// <summary><c>Contains(char)</c>.</summary>
    public const string ContainsChar = "Search.ContainsChar";

    /// <summary><c>Contains(string)</c>, ordinal.</summary>
    public const string ContainsStringOrdinal = "Search.ContainsStringOrdinal";

    /// <summary><c>Contains(string)</c>, case-insensitive.</summary>
    public const string ContainsStringCI = "Search.ContainsStringCI";

    #endregion

    #region Affix

    /// <summary><c>StartsWith</c>, ordinal.</summary>
    public const string StartsWithOrdinal = "Affix.StartsWithOrdinal";

    /// <summary><c>EndsWith</c>, ordinal.</summary>
    public const string EndsWithOrdinal = "Affix.EndsWithOrdinal";

    /// <summary><c>StartsWith</c>, case-insensitive.</summary>
    public const string StartsWithCI = "Affix.StartsWithCI";

    /// <summary><c>EndsWith</c>, case-insensitive.</summary>
    public const string EndsWithCI = "Affix.EndsWithCI";

    /// <summary>"starts with any candidate".</summary>
    public const string StartsWithAny = "Affix.StartsWithAny";

    /// <summary>"ends with any candidate".</summary>
    public const string EndsWithAny = "Affix.EndsWithAny";

    /// <summary>"which candidate matches the start".</summary>
    public const string StartsWithAnyIndex = "Affix.StartsWithAnyIndex";

    /// <summary>"which candidate matches the end".</summary>
    public const string EndsWithAnyIndex = "Affix.EndsWithAnyIndex";

    /// <summary>"which candidate matches the start", case-insensitive.</summary>
    public const string StartsWithAnyIndexCI = "Affix.StartsWithAnyIndexCI";

    /// <summary>Strip a prefix.</summary>
    public const string TrimPrefix = "Affix.TrimPrefix";

    /// <summary>Strip a suffix.</summary>
    public const string TrimSuffix = "Affix.TrimSuffix";

    #endregion

    #region Trim

    /// <summary>Trim the default white space.</summary>
    public const string Trim = "Trim.Trim";

    /// <summary>Trim the leading white space.</summary>
    public const string TrimStart = "Trim.TrimStart";

    /// <summary>Trim the trailing white space.</summary>
    public const string TrimEnd = "Trim.TrimEnd";

    /// <summary>Trim an explicit character set.</summary>
    public const string TrimChars = "Trim.TrimChars";

    /// <summary>Trim a pre-computed search set.</summary>
    public const string TrimSearchValues = "Trim.TrimSearchValues";

    #endregion

    #region Transform

    /// <summary>Upper-casing.</summary>
    public const string AsciiToUpper = "Transform.AsciiToUpper";

    /// <summary>Lower-casing.</summary>
    public const string AsciiToLower = "Transform.AsciiToLower";

    /// <summary>Replace all occurrences.</summary>
    public const string Replace = "Transform.Replace";

    /// <summary>Pad to a target width on the left.</summary>
    public const string PadLeft = "Transform.PadLeft";

    /// <summary>Pad to a target width on the right.</summary>
    public const string PadRight = "Transform.PadRight";

    #endregion

    #region Split

    /// <summary>Split on a single character.</summary>
    public const string SplitChar = "Split.SplitChar";

    /// <summary>Split on a multi-character separator.</summary>
    public const string SplitString = "Split.SplitString";

    /// <summary>Split on any of several characters.</summary>
    public const string SplitAny = "Split.SplitAny";

    /// <summary>Split on a pre-computed search set.</summary>
    public const string SplitAnySearchValues = "Split.SplitAnySearchValues";

    #endregion

    #region NullCheck

    /// <summary>Emptiness check.</summary>
    public const string IsNullOrEmpty = "NullCheck.IsNullOrEmpty";

    /// <summary>White-space check.</summary>
    public const string IsNullOrWhiteSpace = "NullCheck.IsNullOrWhiteSpace";

    #endregion
}
