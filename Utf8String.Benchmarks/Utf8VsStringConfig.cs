// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT

using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Reports;

namespace Utf8String.Benchmarks;

/// <summary>
/// The shared configuration: everything <see cref="DefaultConfig"/> does, but the <c>Ratio</c> column is
/// rendered as a trend (<c>0.83x</c> / <c>1.20x</c>) instead of a bare fraction.
/// </summary>
/// <remarks>
/// A config handed to <c>BenchmarkSwitcher.Run</c> replaces <see cref="DefaultConfig"/>, so it has to be
/// built <em>from</em> it; otherwise BenchmarkDotNet has no console logger and prints
/// "No loggers defined".
/// <para>
/// With <see cref="RatioStyle.Trend"/> the comparison reads at a glance: below <c>1.00x</c> the
/// <c>Utf8String*</c> expansion is faster than the <see cref="string"/> baseline, above it is slower.
/// </para>
/// </remarks>
internal static class Utf8VsStringConfig
{
    public static IConfig Instance { get; } = Create();

    private static IConfig Create()
    {
        SummaryStyle defaults = SummaryStyle.Default;
        return ManualConfig.Create(DefaultConfig.Instance)
            .WithSummaryStyle(new SummaryStyle(
                defaults.CultureInfo,
                defaults.PrintUnitsInHeader,
                defaults.SizeUnit,
                defaults.TimeUnit,
                defaults.PrintUnitsInContent,
                defaults.PrintZeroValuesInContent,
                defaults.MaxParameterColumnWidth,
                RatioStyle.Trend,
                defaults.TextColumnJustification,
                defaults.NumericColumnJustification));
    }
}
