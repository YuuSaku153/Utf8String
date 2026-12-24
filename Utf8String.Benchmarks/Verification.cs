// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Reflection;
using BenchmarkDotNet.Attributes;

namespace Utf8String.Benchmarks;

/// <summary>
/// Lightweight correctness pass (<c>--verify</c>) that pairs every <c>*_String</c> baseline with its
/// <c>*_Utf8</c> counterpart and checks that both sides agree before spending minutes on timings.
/// </summary>
/// <remarks>
/// On the ASCII scenarios byte offsets and char offsets coincide, so the results must match exactly.
/// On the multi-byte scenario a mismatch is reported as <c>INFO</c> rather than <c>FAIL</c>: the two
/// sides genuinely count different things there (bytes versus UTF-16 units, and
/// <see cref="YuuSaku.Text.Utf8SearchValues"/> indexes the first byte of each value only).
/// </remarks>
public static class Verification
{
    private static readonly Type[] BenchmarkTypes =
    [
        typeof(SpanVsStringBenchmarks),
        typeof(MemoryVsStringBenchmarks),
        typeof(SequenceVsStringBenchmarks),
    ];

    /// <summary>Runs the comparison and returns a process exit code.</summary>
    public static int Run()
    {
        Scenario[] scenarios = Scenario.All;
        int passed = 0;
        int failed = 0;
        int info = 0;

        Console.WriteLine();
        Console.WriteLine("=== Correctness pass: Utf8String* expansions vs string ===");
        Console.WriteLine();
        Console.WriteLine(
            string.Create(
                CultureInfo.InvariantCulture,
                $"{"Operation",-32} {"Type",-8} {"Scenario",-12} {"string",-12} {"Utf8String",-12} {"Result",-6}"));
        Console.WriteLine(new string('-', 86));

        foreach (Type type in BenchmarkTypes)
        {
            string typeName = Shorten(type.Name);

            foreach (Scenario scenario in scenarios)
            {
                Utf8VsStringBenchmarkBase instance = (Utf8VsStringBenchmarkBase)Activator.CreateInstance(type)!;
                instance.Scenario = scenario;
                instance.Setup();

                foreach (MethodInfo baseline in Baselines(type))
                {
                    string stem = baseline.Name[..^"_String".Length];
                    MethodInfo? counterpart = type.GetMethod(stem + "_Utf8", BindingFlags.Public | BindingFlags.Instance);
                    if (counterpart is null)
                    {
                        Console.WriteLine($"{stem,-32} {typeName,-8} {scenario.Name,-12} {"",-12} {"",-12} {"MISSING",-6}");
                        failed++;
                        continue;
                    }

                    object? expected;
                    object? actual;
                    try
                    {
                        expected = baseline.Invoke(instance, null);
                        actual = counterpart.Invoke(instance, null);
                    }
                    catch (TargetInvocationException ex)
                    {
                        Exception inner = ex.InnerException ?? ex;
                        Console.WriteLine($"{stem,-32} {typeName,-8} {scenario.Name,-12} {"",-12} {"",-12} {"THREW: " + inner.GetType().Name,-6}");
                        failed++;
                        continue;
                    }

                    bool equal = Normalize(expected) == Normalize(actual);
                    string verdict;
                    if (equal)
                    {
                        verdict = "PASS";
                        passed++;
                    }
                    else if (scenario.IsAscii)
                    {
                        verdict = "FAIL";
                        failed++;
                    }
                    else
                    {
                        verdict = "INFO";
                        info++;
                    }

                    Console.WriteLine(
                        string.Create(
                            CultureInfo.InvariantCulture,
                            $"{stem,-32} {typeName,-8} {scenario.Name,-12} {Show(expected),-12} {Show(actual),-12} {verdict,-6}"));
                }
            }
        }

        Console.WriteLine(new string('-', 86));
        Console.WriteLine($"PASS: {passed}   FAIL: {failed}   INFO (multi-byte, expected to differ): {info}");
        Console.WriteLine();
        return failed == 0 ? 0 : 1;
    }

    private static IEnumerable<MethodInfo> Baselines(Type type) =>
        type
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.GetCustomAttribute<BenchmarkAttribute>()?.Baseline == true)
            .OrderBy(m => m.Name, StringComparer.Ordinal);

    private static string Shorten(string typeName) => typeName switch
    {
        "SpanVsStringBenchmarks" => "Span",
        "MemoryVsStringBenchmarks" => "Memory",
        "SequenceVsStringBenchmarks" => "Sequence",
        _ => typeName,
    };

    // Byte offsets and char offsets are both "an index"; widen so int and long compare equal.
    private static long? Normalize(object? value) => value switch
    {
        null => null,
        bool flag => flag ? 1L : 0L,
        int i => i,
        long l => l,
        _ => throw new NotSupportedException($"Unexpected benchmark return type {value.GetType().Name}."),
    };

    private static string Show(object? value) => value switch
    {
        null => "null",
        bool flag => flag ? "true" : "false",
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };
}
