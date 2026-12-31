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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringMemory"/> at any of a set of separator <see cref="Utf8StringMemory"/> values.<br/>
    /// <see cref="Utf8StringMemory"/> 区切りのセットのいずれかで <see cref="Utf8StringMemory"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separators are concatenated into a single byte buffer when the sequence is created, so the longest matching separator is used for each split.<br/>
    /// 区切り文字列はシーケンスの作成時に一つのバイトバッファへ連結されるため、各分割で最も長く一致する区切りが使用されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public class Utf8StringMemoryStringsSplitAnyEnumerable : IEnumerable<Utf8StringMemory>
    {
        private readonly Utf8StringMemory _source;
        private readonly StringSplitOptions _options;
        private readonly Utf8SearchValues _searchValues;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemoryStringsSplitAnyEnumerable"/> struct and copies each separator string into a single byte buffer.<br/>
        /// <see cref="Utf8StringMemoryStringsSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化し、各区切り文字列を一つのバイトバッファへコピーします。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separators">The set of <see cref="Utf8StringMemory"/> values that delimit the substrings. <br/>
        /// サブ文字列を区切る <see cref="Utf8StringMemory"/> のセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringMemoryStringsSplitAnyEnumerable(in Utf8StringMemory source, in Utf8StringMultiSpan separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _searchValues = new Utf8SearchValues(separators);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator strings.<br/>
        /// 区切り文字列のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringMemoryStringsSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringMemoryStringsSplitAnyEnumerable.Enumerator"/>。</returns>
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
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringMemory"/> split by a set of separator <see cref="Utf8StringMemory"/>s.<br/>
        /// <see cref="Utf8StringMemory"/> のセットで分割された <see cref="Utf8StringMemory"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringMemory>, IEnumerator, IDisposable
        {
            private readonly Utf8StringMemory _source;
            private readonly StringSplitOptions _options;
            private readonly Utf8SearchValues _searchValues;
            private byte[] _buffer;
            private Utf8StringMemory _sliced;
            private Utf8StringMemory _current;
            private bool _last;
            object IEnumerator.Current => Current;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringMemory Current => _current;

            internal Enumerator(Utf8StringMemoryStringsSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _searchValues = enumerable._searchValues;

                var bufferLength = Utf8String.IndexOfAnyHelper.GetBufferLength(_searchValues.StartBytes.Length);
                _buffer = ArrayPool<byte>.Shared.Rent(bufferLength);

                _current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                if (_buffer == null)
                {
                    throw new ObjectDisposedException(nameof(Utf8StringMemoryStringsSplitAnyEnumerable));
                }

                var helper = new Utf8String.IndexOfAnyHelper(_searchValues, _buffer);
                var index = helper.IndexOfAny(in _sliced, out _current, out _sliced, out _);

                while (index >= 0)
                {
                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        _current = _current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (_current.Length == 0))
                    {
                        index = helper.IndexOfAny(in _sliced, out _current, out _sliced, out _);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _current = _current.Trim();
                }

                if (_last)
                {
                    _last = false;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (_current.Length == 0))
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
                if (_buffer == null)
                {
                    throw new ObjectDisposedException(nameof(Utf8StringMemoryStringsSplitAnyEnumerable));
                }

                _current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            /// <summary>
            /// Dispose
            /// </summary>
            public void Dispose()
            {
                if (_buffer != null)
                {
                    ArrayPool<byte>.Shared.Return(_buffer);
                    _buffer = null!;
                }
            }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringMemory"/> at any of a set of separator <see cref="Utf8StringMemory"/> values.<br/>
    /// <see cref="Utf8StringMemory"/> 区切りのセットのいずれかで <see cref="Utf8StringMemory"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separators are concatenated into a single byte buffer when the sequence is created, so the longest matching separator is used for each split.<br/>
    /// 区切り文字列はシーケンスの作成時に一つのバイトバッファへ連結されるため、各分割で最も長く一致する区切りが使用されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringMemoryStringsSplitAnyRefEnumerable
    {
        private readonly Utf8StringMemory _source;
        private readonly StringSplitOptions _options;
        private readonly Utf8StringMultiSpan _separators;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemoryStringsSplitAnyRefEnumerable"/> struct and copies each separator string into a single byte buffer.<br/>
        /// <see cref="Utf8StringMemoryStringsSplitAnyRefEnumerable"/> 構造体の新しいインスタンスを初期化し、各区切り文字列を一つのバイトバッファへコピーします。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separators">The set of <see cref="Utf8StringMemory"/> values that delimit the substrings. <br/>
        /// サブ文字列を区切る <see cref="Utf8StringMemory"/> のセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringMemoryStringsSplitAnyRefEnumerable(in Utf8StringMemory source, in Utf8StringMultiSpan separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator strings.<br/>
        /// 区切り文字列のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringMemoryStringsSplitAnyRefEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringMemoryStringsSplitAnyRefEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringMemory"/> split by a set of separator <see cref="Utf8StringMemory"/>s.<br/>
        /// <see cref="Utf8StringMemory"/> のセットで分割された <see cref="Utf8StringMemory"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringMemory _source;
            private readonly StringSplitOptions _options;
            private readonly ConcatenateUtf8Strings _separators;
            private readonly Utf8String.IndexOfAnyHelper _helper;
            private byte[] _buffer;
            private Utf8StringMemory _sliced;
            private Utf8StringMemory _current;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringMemory Current => _current;

            internal Enumerator(scoped in Utf8StringMemoryStringsSplitAnyRefEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;

                var bufferLength1 = ConcatenateUtf8Strings.GetBufferLength(in enumerable._separators);
                var bufferLength2 = Utf8String.IndexOfAnyHelper.GetBufferLength(enumerable._separators.StartBytes.Length);
                _buffer = ArrayPool<byte>.Shared.Rent(bufferLength1 + bufferLength2);
                _separators = ConcatenateUtf8Strings.Create(in enumerable._separators, _buffer.AsSpan(0, bufferLength1));
                _helper = new Utf8String.IndexOfAnyHelper(_separators, _buffer.AsSpan(bufferLength1));

                _current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                if (_buffer == null)
                {
                    throw new ObjectDisposedException(nameof(Utf8StringMemoryStringsSplitAnyEnumerable));
                }

                var index = _helper.IndexOfAny(_sliced, out _current, out _sliced, out int matchIndex);

                while (index >= 0)
                {
                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        _current = _current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (_current.Length == 0))
                    {
                        index = _helper.IndexOfAny(_sliced, out _current, out _sliced, out matchIndex);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _current = _current.Trim();
                }

                if (_last)
                {
                    _last = false;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (_current.Length == 0))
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
                if (_buffer == null)
                {
                    throw new ObjectDisposedException(nameof(Utf8StringMemoryStringsSplitAnyEnumerable));
                }

                _current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            /// <summary>
            /// Dispose
            /// </summary>
            public void Dispose()
            {
                if (_buffer != null)
                {
                    ArrayPool<byte>.Shared.Return(_buffer);
                    _buffer = null!;
                }
            }
        }
    }
}
