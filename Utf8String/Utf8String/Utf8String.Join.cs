// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8String
    {
        /// <summary>
        /// Joins multiple Utf8StringMemory values with the specified separator.<br/>
        /// 指定された区切り文字で複数の Utf8StringMemory 値を結合します。
        /// </summary>
        /// <param name="separator">The separator to insert between values. / 値の間に挿入する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        public static Utf8StringSequence Join(in Utf8StringSpan separator, params scoped ReadOnlySpan<Utf8StringMemory> values)
        {
            if (values.Length <= 0)
            {
                return default;
            }

            var separatormemory = separator.ToMemory();
            var segmentHelper = new Utf8StringBuilder();

            segmentHelper.Append(values[0]);

            for (int i = 1; i < values.Length; i++)
            {
                segmentHelper.Append(separatormemory);
                segmentHelper.Append(values[i]);
            }

            return segmentHelper.AsStringSequence();
        }

        /// <summary>
        /// Joins multiple Utf8StringSequence values with the specified separator.<br/>
        /// 指定された区切り文字で複数の Utf8StringSequence 値を結合します。
        /// </summary>
        /// <param name="separator">The separator to insert between values. / 値の間に挿入する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        public static Utf8StringSequence Join(in Utf8StringSpan separator, params scoped ReadOnlySpan<Utf8StringSequence> values)
        {
            if (values.Length <= 0)
            {
                return default;
            }

            var separatormemory = separator.ToMemory();
            var segmentHelper = new Utf8StringBuilder();

            segmentHelper.Append(values[0]);

            for (int i = 1; i < values.Length; i++)
            {
                segmentHelper.Append(separatormemory);

                if (values[i].Length > 0)
                {
                    segmentHelper.Append(values[i]);
                }
            }

            return segmentHelper.AsStringSequence();
        }

        /// <summary>
        /// Joins multiple Utf8StringMemory values with the specified separator.<br/>
        /// 指定された区切り文字で複数の Utf8StringMemory 値を結合します。
        /// </summary>
        /// <param name="separator">The separator to insert between values. / 値の間に挿入する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        public static Utf8StringSequence Join(in Utf8StringSpan separator, IEnumerable<Utf8StringMemory> values)
        {
            ArgumentNullException.ThrowIfNull(values, nameof(values));

            var enumerator = values.GetEnumerator();

            if (!enumerator.MoveNext())
            {
                return default;
            }

            var separatormemory = separator.ToMemory();
            var segmentHelper = new Utf8StringBuilder();

            segmentHelper.Append(enumerator.Current);

            while (enumerator.MoveNext())
            {
                segmentHelper.Append(separatormemory);
                segmentHelper.Append(enumerator.Current);
            }

            return segmentHelper.AsStringSequence();
        }

        /// <summary>
        /// Joins multiple Utf8StringSequence values with the specified separator.<br/>
        /// 指定された区切り文字で複数の Utf8StringSequence 値を結合します。
        /// </summary>
        /// <param name="separator">The separator to insert between values. / 値の間に挿入する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence Join(in Utf8StringSpan separator, IEnumerable<Utf8StringSequence> values)
        {
            ArgumentNullException.ThrowIfNull(values, nameof(values));

            return Join(separator, values.Select(static x =>
            {
                x = x.Slice(0);
                if (x.IsSingleSegment)
                {
                    return x.First;
                }
                else
                {
                    return x.ToMemory();
                }
            }));
        }

        /// <summary>
        /// Joins the specified values with the given separator.<br/>
        /// 指定された区切り文字で値を結合します。
        /// </summary>
        /// <param name="separator">The separator to use between values. / 値の間に使用する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        public static Utf8StringSequence Join(in Utf8StringSpan separator, params scoped ReadOnlySpan<Object?> values)
        {
            if (values.Length <= 0)
            {
                return default;
            }

            static byte[] Convert(Object? obj)
            {
                var str = obj?.ToString();
                if (!string.IsNullOrEmpty(str))
                {
                    return Encoding.UTF8.GetBytes(str);
                }
                else
                {
                    return Array.Empty<byte>();
                }
            }

            var separatormemory = separator.ToMemory();
            var segmentHelper = new Utf8StringBuilder();

            segmentHelper.Append(Convert(values[0]));

            for (int i = 1; i < values.Length; i++)
            {
                segmentHelper.Append(separatormemory);
                segmentHelper.Append(Convert(values[i]));
            }

            return segmentHelper.AsStringSequence();
        }

        /// <summary>
        /// Joins the specified values with the given separator.<br/>
        /// 指定された区切り文字で値を結合します。
        /// </summary>
        /// <param name="separator">The separator to use between values. / 値の間に使用する区切り文字。</param>
        /// <param name="values">The values to join. / 結合する値。</param>
        /// <returns>The joined Utf8StringSequence. / 結合された Utf8StringSequence。</returns>
        public static Utf8StringSequence Join(in Utf8StringSpan separator, IEnumerable<Object?> values)
        {
            ArgumentNullException.ThrowIfNull(values, nameof(values));

            var enumerator = values.GetEnumerator();

            if (!enumerator.MoveNext())
            {
                return default;
            }

            static byte[] Convert(Object? obj)
            {
                var str = obj?.ToString();
                if (!string.IsNullOrEmpty(str))
                {
                    return Encoding.UTF8.GetBytes(str);
                }
                else
                {
                    return Array.Empty<byte>();
                }
            }

            var separatormemory = separator.ToMemory();
            var segmentHelper = new Utf8StringBuilder();

            segmentHelper.Append(Convert(enumerator.Current));

            while (enumerator.MoveNext())
            {
                segmentHelper.Append(separatormemory);
                segmentHelper.Append(Convert(enumerator.Current));
            }

            return segmentHelper.AsStringSequence();
        }

    }
}

