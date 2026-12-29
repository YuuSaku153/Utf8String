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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at a single separator byte.<br/>
    /// 一つの区切りバイトで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSequenceByteSplitEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSequenceByteSplitEnumerable.Enumerator"/> returned by <see cref="Utf8StringSequenceByteSplitEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSequenceByteSplitEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSequenceByteSplitEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Utf8StringSequenceByteSplitEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceByteSplitEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceByteSplitEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separator">The byte value that delimits the substrings. <br/>
        /// サブ文字列を区切るバイト値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceByteSplitEnumerable(in Utf8StringSequence source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator byte.<br/>
        /// 区切りバイトで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceByteSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceByteSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a byte separator.<br/>
        /// バイト区切り文字で分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly byte _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;
            object IEnumerator.Current => Current;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(Utf8StringSequenceByteSplitEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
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
                var index = _sliced.IndexOfAny(_separator);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + 1);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_separator);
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

            /// <summary>
            /// Dispose
            /// </summary>
            public void Dispose() { }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at a single separator byte.<br/>
    /// 一つの区切りバイトで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSequenceByteSplitRefEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSequenceByteSplitRefEnumerable.Enumerator"/> returned by <see cref="Utf8StringSequenceByteSplitRefEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSequenceByteSplitRefEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSequenceByteSplitRefEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSequenceByteSplitRefEnumerable
    {
        private readonly Utf8StringSequence _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceByteSplitRefEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceByteSplitRefEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separator">The byte value that delimits the substrings. <br/>
        /// サブ文字列を区切るバイト値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceByteSplitRefEnumerable(in Utf8StringSequence source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator byte.<br/>
        /// 区切りバイトで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceByteSplitRefEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceByteSplitRefEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a byte separator.<br/>
        /// バイト区切り文字で分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly byte _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSequenceByteSplitRefEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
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
                var index = _sliced.IndexOfAny(_separator);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + 1);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_separator);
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

            /// <summary>
            /// Dispose
            /// </summary>
            public void Dispose() { }
        }
    }
}
