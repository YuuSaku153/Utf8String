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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator bytes.<br/>
    /// 区切りバイトのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The sequence is produced by <see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator"/> and no substring is calculated until <see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator.MoveNext"/> is called.<br/>
    /// このシーケンスは <see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator"/> によって生成され、<see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator.MoveNext"/> が呼び出されるまでサブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Utf8StringSequenceBytesSplitAnyEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _separators;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceBytesSplitAnyEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceBytesSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of bytes that delimit the substrings. <br/>
        /// サブ文字列を区切るバイトのセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceBytesSplitAnyEnumerable(in Utf8StringSequence source, ReadOnlyMemory<byte> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator bytes.<br/>
        /// 区切りバイトのいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceBytesSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator bytes.<br/>
        /// バイト区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private ReadOnlyMemory<byte> _separators;
            private Utf8StringSequence _sliced;
            private bool _last;
            object IEnumerator.Current => Current;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(Utf8StringSequenceBytesSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separators = enumerable._separators;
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
                var index = _sliced.IndexOfAny(_separators.Span);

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
                        index = _sliced.IndexOfAny(_separators.Span);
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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator bytes.<br/>
    /// 区切りバイトのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The sequence is produced by <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator"/> and no substring is calculated until <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator.MoveNext"/> is called.<br/>
    /// このシーケンスは <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator"/> によって生成され、<see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator.MoveNext"/> が呼び出されるまでサブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSequenceBytesSplitAnyRefEnumerable
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _separators;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of bytes that delimit the substrings. <br/>
        /// サブ文字列を区切るバイトのセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSequenceBytesSplitAnyRefEnumerable(in Utf8StringSequence source, ReadOnlyMemory<byte> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator bytes.<br/>
        /// 区切りバイトのいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSequenceBytesSplitAnyRefEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator bytes.<br/>
        /// バイト区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private ReadOnlyMemory<byte> _separators;
            private Utf8StringSequence _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSequenceBytesSplitAnyRefEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separators = enumerable._separators;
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
                var index = _sliced.IndexOfAny(_separators.Span);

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
                        index = _sliced.IndexOfAny(_separators.Span);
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
