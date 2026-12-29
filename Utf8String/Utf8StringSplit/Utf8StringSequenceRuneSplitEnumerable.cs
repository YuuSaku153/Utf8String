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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at a single separator <see cref="Rune"/>.<br/>
    /// 一つの区切り <see cref="Rune"/> で <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator <see cref="Rune"/> is UTF-8 encoded when the enumerator is created, so the split is performed on bytes.<br/>
    /// 区切り <see cref="Rune"/> は列挙子の作成時に UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Utf8StringSequenceRuneSplitEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly Rune _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceRuneSplitEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceRuneSplitEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separator">The <see cref="Rune"/> value that delimits the substrings. <br/>
        /// サブ文字列を区切る <see cref="Rune"/> 値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceRuneSplitEnumerable(in Utf8StringSequence source, Rune separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator rune.<br/>
        /// 区切りルーンで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceRuneSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceRuneSplitEnumerable.Enumerator"/>。</returns>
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
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a Rune separator.<br/>
        /// Rune 区切り文字で分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly Rune _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;
            private readonly byte _separator0;
            private readonly byte _separator1;
            private readonly byte _separator2;
            private readonly byte _separator3;
            private readonly int _separatorLen;
            object IEnumerator.Current => Current;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(Utf8StringSequenceRuneSplitEnumerable enumerable)
            {
                _options = enumerable._options;
                _source = enumerable._source;
                _separator = enumerable._separator;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;

                var buffer = (stackalloc byte[4]);
                _separatorLen = enumerable._separator.EncodeToUtf8(buffer);
                _separator0 = buffer[0];
                _separator1 = buffer[1];
                _separator2 = buffer[2];
                _separator3 = buffer[3];
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var buffer = (stackalloc byte[4] {
                    _separator0,
                    _separator1,
                    _separator2,
                    _separator3
                });
                buffer = buffer.Slice(0, _separatorLen);
                var index = _sliced.IndexOf(new Utf8StringSpan(buffer));

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separatorLen);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(new Utf8StringSpan(buffer));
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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at a single separator <see cref="Rune"/>.<br/>
    /// 一つの区切り <see cref="Rune"/> で <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator <see cref="Rune"/> is UTF-8 encoded when the enumerator is created, so the split is performed on bytes.<br/>
    /// 区切り <see cref="Rune"/> は列挙子の作成時に UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSequenceRuneSplitRefEnumerable
    {
        private readonly Utf8StringSequence _source;
        private readonly Rune _separator;
        private readonly StringSplitOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceRuneSplitRefEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceRuneSplitRefEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separator">The <see cref="Rune"/> value that delimits the substrings. <br/>
        /// サブ文字列を区切る <see cref="Rune"/> 値。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceRuneSplitRefEnumerable(in Utf8StringSequence source, Rune separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator rune.<br/>
        /// 区切りルーンで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceRuneSplitRefEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceRuneSplitRefEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a Rune separator.<br/>
        /// Rune 区切り文字で分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator :  IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly Rune _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;

            private readonly byte _separator0;
            private readonly byte _separator1;
            private readonly byte _separator2;
            private readonly byte _separator3;
            private readonly int _separatorLen;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSequenceRuneSplitRefEnumerable enumerable)
            {
                _options = enumerable._options;
                _source = enumerable._source;
                _separator = enumerable._separator;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;

                var buffer = (stackalloc byte[4]);
                _separatorLen = enumerable._separator.EncodeToUtf8(buffer);
                _separator0 = buffer[0];
                _separator1 = buffer[1];
                _separator2 = buffer[2];
                _separator3 = buffer[3];
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var buffer = (stackalloc byte[4] {
                    _separator0,
                    _separator1,
                    _separator2,
                    _separator3
                });
                buffer = buffer.Slice(0, _separatorLen);
                var index = _sliced.IndexOf(new Utf8StringSpan(buffer));

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separatorLen);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(new Utf8StringSpan(buffer));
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
