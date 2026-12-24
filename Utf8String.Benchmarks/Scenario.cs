// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;

namespace Utf8String.Benchmarks;

/// <summary>
/// One logical piece of text used by every benchmark. The same content is materialised as a UTF-16
/// <see cref="string"/> on the BCL side and as UTF-8 bytes on the <c>Utf8String*</c> side, so a
/// benchmark measures the operation itself rather than any encode/decode step.
/// </summary>
public sealed class Scenario
{
    /// <summary>Short ASCII text: exposes fixed per-call overhead.</summary>
    public static Scenario Ascii64 { get; } = Build("Ascii-64B", ascii: true, targetChars: 56);

    /// <summary>Medium ASCII text: exposes scanning throughput.</summary>
    public static Scenario Ascii4K { get; } = Build("Ascii-4KB", ascii: true, targetChars: 4000);

    /// <summary>Medium multi-byte text: 2-3 bytes per character, plus one 4-byte emoji.</summary>
    public static Scenario Utf8MultiByte2K { get; } = Build("Utf8-2KB", ascii: false, targetChars: 700);

    /// <summary>All scenarios, honouring the optional <c>UTF8BENCH_SCENARIOS</c> filter.</summary>
    public static Scenario[] All { get; } = Resolve();

    private Scenario(string name, bool isAscii)
    {
        Name = name;
        IsAscii = isAscii;
    }

    /// <summary>Display name shown as a BenchmarkDotNet column.</summary>
    public string Name { get; }

    /// <summary><see langword="true"/> when every character is one UTF-8 byte, so byte and char indexes agree.</summary>
    public bool IsAscii { get; }

    /// <summary>The text under test, wrapped in whitespace so the <c>Trim*</c> family has work to do.</summary>
    public required string Text { get; init; }

    /// <summary>A substring sitting near the middle of <see cref="Body"/>.</summary>
    public required string Needle { get; init; }

    /// <summary>The first characters of <see cref="Body"/>; matches <c>StartsWith</c>.</summary>
    public required string Prefix { get; init; }

    /// <summary>The last characters of <see cref="Body"/>; matches <c>EndsWith</c>.</summary>
    public required string Suffix { get; init; }

    /// <summary>Value replaced by <see cref="NewValue"/>.</summary>
    public required string OldValue { get; init; }

    /// <summary>Replacement value.</summary>
    public required string NewValue { get; init; }

    /// <summary>Single character separator that occurs many times.</summary>
    public required char CharSeparator { get; init; }

    /// <summary>Multi-character separator that occurs many times.</summary>
    public required string StringSeparator { get; init; }

    /// <summary>A character that never occurs in <see cref="Text"/>, so a search has to scan everything.</summary>
    public char RareChar { get; init; } = '~';

    /// <summary>A substring that never occurs in <see cref="Text"/>, so a search has to scan everything.</summary>
    public string RareNeedle { get; init; } = "~absent~";

    /// <summary>Character set for the <c>*Any</c> family.</summary>
    public required char[] AnyOf { get; init; }

    /// <summary>Character set for the <c>Trim*</c> family.</summary>
    public required char[] TrimChars { get; init; }

    /// <summary>Candidate prefixes; <see cref="Prefix"/> sits at index 2.</summary>
    public required string[] Prefixes { get; init; }

    /// <summary>Candidate suffixes; <see cref="Suffix"/> sits at index 2.</summary>
    public required string[] Suffixes { get; init; }

    /// <summary>Number of UTF-8 bytes <see cref="Text"/> occupies.</summary>
    public int Utf8ByteCount => Encoding.UTF8.GetByteCount(Text);

    /// <inheritdoc/>
    public override string ToString() => Name;

    private static Scenario Build(string name, bool ascii, int targetChars)
    {
        string[] tokens = ascii
            ? ["alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliet"]
            : ["こんにちは", "世界", "日本語", "テキスト", "絵文字", "データ", "テスト", "エンコーディング", "高速", "ライブラリ"];

        var body = new StringBuilder();
        int count = 0;
        while (body.Length < targetChars)
        {
            if (count > 0)
            {
                body.Append(", ");
            }

            body.Append(tokens[count % tokens.Length]);
            body.Append(count.ToString(CultureInfo.InvariantCulture));
            count++;
        }

        // One 4-byte code point in the multi-byte scenario, so surrogate handling is exercised too.
        string text = ascii ? body.ToString() : body + ", 😀9999";
        string needleIndex = ((int)(count * 0.6)).ToString(CultureInfo.InvariantCulture);

        return new Scenario(name, ascii)
        {
            Text = "\t  " + text + "  \t",
            Needle = tokens[int.Parse(needleIndex, CultureInfo.InvariantCulture) % tokens.Length] + needleIndex,
            Prefix = text[..Math.Min(12, text.Length)],
            Suffix = text[^Math.Min(12, text.Length)..],
            OldValue = tokens[0],
            NewValue = "X" + tokens[0] + "X",
            CharSeparator = ',',
            StringSeparator = ", ",
            AnyOf = ['9', '7', 'X', 'Ω', 'ン'],
            TrimChars = [' ', '\t'],
            Prefixes = ["ZZZ", "Qqq", text[..Math.Min(12, text.Length)], "Mmm"],
            Suffixes = ["zzz", "qqq", text[^Math.Min(12, text.Length)..], "mmm"],
        };
    }

    private static Scenario[] Resolve()
    {
        string? filter = Environment.GetEnvironmentVariable("UTF8BENCH_SCENARIOS");
        if (string.IsNullOrWhiteSpace(filter))
        {
            return [Ascii64, Ascii4K, Utf8MultiByte2K];
        }

        List<Scenario> selected = [];
        foreach (string raw in filter.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            Scenario? match = new[] { Ascii64, Ascii4K, Utf8MultiByte2K }
                .FirstOrDefault(s => s.Name.Equals(raw, StringComparison.OrdinalIgnoreCase) || s.Name.StartsWith(raw, StringComparison.OrdinalIgnoreCase));

            if (match is null)
            {
                throw new InvalidOperationException($"Unknown scenario '{raw}'. Available: Ascii-64B, Ascii-4KB, Utf8-2KB.");
            }

            selected.Add(match);
        }

        return [.. selected];
    }
}
