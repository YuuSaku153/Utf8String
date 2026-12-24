// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using System.Runtime;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using Utf8String.Benchmarks;

PrintHeader();

// --verify: compare the results of every pair without timing anything.
if (args.Length > 0 && args[0] == "--verify")
{
    return Verification.Run();
}

// --quick: same table, far fewer iterations. Good for a sanity check before the real run.
string[] benchArgs = args.Length > 0 && args[0] == "--quick"
    ? ["--job", "Short", ..args[1..]]
    : args;

BenchmarkSwitcher switcher = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly);
IEnumerable<Summary> summaries = benchArgs.Length == 0
    ? switcher.RunAll(Utf8VsStringConfig.Instance)
    : switcher.Run(benchArgs, Utf8VsStringConfig.Instance);

return summaries.Any(s => s.HasCriticalValidationErrors) ? 1 : 0;

static void PrintHeader()
{
    Console.WriteLine();
    Console.WriteLine("=== Utf8String* expansions vs string ===");
    Console.WriteLine($"Runtime      : {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.ProcessArchitecture})");
    Console.WriteLine($"OS           : {RuntimeInformation.OSDescription}");
    Console.WriteLine($"GC           : server={GCSettings.IsServerGC}, latency={GCSettings.LatencyMode}");
    Console.WriteLine("Scenarios    : " + string.Join(", ", Array.ConvertAll(Scenario.All, s => $"{s.Name} ({s.Text.Length} chars / {s.Utf8ByteCount} bytes)")));
    Console.WriteLine();
    Console.WriteLine("Ratio < 1.00x means the Utf8String* expansion is FASTER than the string baseline.");
    Console.WriteLine();
}
