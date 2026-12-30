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
    /// Represents the lazy Memory of substrings produced by splitting a <see cref="Utf8StringMemory"/> at a single separator byte.<br/>
    /// 一つの区切りバイトで <see cref="Utf8StringMemory"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringMemoryByteSplitEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringMemoryByteSplitEnumerable.Enumerator"/> returned by <see cref="Utf8StringMemoryByteSplitEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringMemoryByteSplitEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringMemoryByteSplitEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Utf8StringMemoryByteSplitEnumerable : IEnumerable<Utf8StringMemory>
    {
        private readonly Utf8StringMemory _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemoryByteSplitEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringMemoryByteSplitEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separator">The byte value that delimits the substrings. <br/>
        /// サブ文字列を区切るバイト値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringMemoryByteSplitEnumerable(in Utf8StringMemory source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator byte.<br/>
        /// 区切りバイトで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringMemoryByteSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringMemoryByteSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator<Utf8StringMemory> IEnumerable<Utf8StringMemory>.GetEnumerator()
        {
            return new Enumerator(this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringMemory"/> split by a byte separator.<br/>
        /// バイト区切り文字で分割された <see cref="Utf8StringMemory"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringMemory>, IEnumerator, IDisposable
        {
            private readonly Utf8StringMemory _source;
            private readonly byte _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringMemory _sliced;
            private bool _last;
            object IEnumerator.Current => Current;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringMemory Current { get; private set; }

            internal Enumerator(Utf8StringMemoryByteSplitEnumerable enumerable)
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
    /// Represents the lazy Memory of substrings produced by splitting a <see cref="Utf8StringMemory"/> at a single separator byte.<br/>
    /// 一つの区切りバイトで <see cref="Utf8StringMemory"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringMemoryByteSplitRefEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringMemoryByteSplitRefEnumerable.Enumerator"/> returned by <see cref="Utf8StringMemoryByteSplitRefEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringMemoryByteSplitRefEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringMemoryByteSplitRefEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringMemoryByteSplitRefEnumerable
    {
        private readonly Utf8StringMemory _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemoryByteSplitRefEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringMemoryByteSplitRefEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separator">The byte value that delimits the substrings. <br/>
        /// サブ文字列を区切るバイト値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringMemoryByteSplitRefEnumerable(in Utf8StringMemory source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator byte.<br/>
        /// 区切りバイトで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringMemoryByteSplitRefEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringMemoryByteSplitRefEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringMemory"/> split by a byte separator.<br/>
        /// バイト区切り文字で分割された <see cref="Utf8StringMemory"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringMemory _source;
            private readonly byte _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringMemory _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringMemory Current { get; private set; }

            internal Enumerator(scoped in Utf8StringMemoryByteSplitRefEnumerable enumerable)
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
