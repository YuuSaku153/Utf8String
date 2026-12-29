// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at a single separator <see cref="Utf8StringSpan"/>.<br/>
    /// 一つの区切り <see cref="Utf8StringSpan"/> で <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator is matched with <see cref="StringComparison.Ordinal"/> semantics, so only byte-identical occurrences delimit a substring.<br/>
    /// 区切りは <see cref="StringComparison.Ordinal"/> の意味論で一致判定されるため、バイト列が完全に一致する箇所のみが区切りとなります。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanStringSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly Utf8StringSpan _separator;
        private readonly StringSplitOptions _options;

        internal Utf8StringSpanStringSplitEnumerable(scoped in Utf8StringSpan source, Utf8StringSpan separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator <see cref="Utf8StringSpan"/>.<br/>
        /// 区切り <see cref="Utf8StringSpan"/> で区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanStringSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanStringSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by a <see cref="Utf8StringSpan"/> separator.<br/>
        /// <see cref="Utf8StringSpan"/> 区切りで分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator
        {
            private readonly Utf8StringSpan _source;
            private readonly Utf8StringSpan _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped  in Utf8StringSpanStringSplitEnumerable enumerable)
            {
                _options = enumerable._options;
                _source = enumerable._source;
                _separator = enumerable._separator;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var index = _sliced.IndexOf(_separator, StringComparison.Ordinal);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separator.Length);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(_separator, StringComparison.Ordinal);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }
        }
    }
}
