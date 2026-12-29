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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at any of a set of separator bytes.<br/>
    /// 区切りバイトのセットのいずれかで <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSpanBytesSplitAnyEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSpanBytesSplitAnyEnumerable.Enumerator"/> returned by <see cref="Utf8StringSpanBytesSplitAnyEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSpanBytesSplitAnyEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSpanBytesSplitAnyEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanBytesSplitAnyEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlySpan<byte> _separators;

        internal Utf8StringSpanBytesSplitAnyEnumerable(in Utf8StringSpan source, ReadOnlySpan<byte> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator bytes.<br/>
        /// 区切りバイトのいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanBytesSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanBytesSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by any of a set of byte separators.<br/>
        /// バイトのセットのいずれかで分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringSpan _source;
            private readonly StringSplitOptions _options;
            private ReadOnlySpan<byte> _separators;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanBytesSplitAnyEnumerable enumerable)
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
                var index = _sliced.IndexOfAny(_separators);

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
                        index = _sliced.IndexOfAny(_separators);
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
            public void Dispose()
            {

            }
        }
    }


    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at any of the separator strings held by a <see cref="Utf8StringMultiSpan"/>.<br/>
    /// <see cref="Utf8StringMultiSpan"/> が保持する区切り文字列のセットのいずれかで <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSpanStringsSplitAnyEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSpanStringsSplitAnyEnumerable.Enumerator"/> returned by <see cref="Utf8StringSpanStringsSplitAnyEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSpanStringsSplitAnyEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSpanStringsSplitAnyEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanStringsSplitAnyEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly StringSplitOptions _options;
        private readonly Utf8StringMultiSpan _separators;

        internal Utf8StringSpanStringsSplitAnyEnumerable(in Utf8StringSpan source, scoped in Utf8StringMultiSpan separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator strings.<br/>
        /// 区切り文字列のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanStringsSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanStringsSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by any of the strings held by a <see cref="Utf8StringMultiSpan"/>.<br/>
        /// <see cref="Utf8StringMultiSpan"/> が保持する文字列のいずれかで分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// The whole matched separator string is consumed, so the remainder of the source starts after the separator.<br/>
        /// 一致した区切り文字列全体が消費されるため、残りのソースは区切り文字列の直後から始まります。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringSpan _source;
            private readonly StringSplitOptions _options;
            private readonly ConcatenateUtf8Strings _separators;
            private readonly Utf8String.IndexOfAnyHelper _helper;
            private byte[] _buffer;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanStringsSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;

                var bufferLength1 = ConcatenateUtf8Strings.GetBufferLength(in enumerable._separators);
                var bufferLength2 = Utf8String.IndexOfAnyHelper.GetBufferLength(enumerable._separators.StartBytes);
                _buffer = ArrayPool<byte>.Shared.Rent(bufferLength1 + bufferLength2);
                _separators = ConcatenateUtf8Strings.Create(in enumerable._separators, _buffer.AsSpan(0, bufferLength1));
                _helper = new Utf8String.IndexOfAnyHelper(_separators, _buffer.AsSpan(bufferLength1));

                Current = default;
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
                var index = _helper.IndexOfAny(_sliced, out int matchIndex);

                while (index >= 0)
                {
                    var range = _separators.Ranges[matchIndex];
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separators.Concatenated[range].Length);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _helper.IndexOfAny(_sliced, out matchIndex);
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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at any of the separator values registered in a <see cref="Utf8SearchValues"/>.<br/>
    /// <see cref="Utf8SearchValues"/> に登録された区切り値のいずれかで <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSpanSearchValuesSplitEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSpanSearchValuesSplitEnumerable.Enumerator"/> returned by <see cref="Utf8StringSpanSearchValuesSplitEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSpanSearchValuesSplitEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSpanSearchValuesSplitEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanSearchValuesSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly StringSplitOptions _options;
        private readonly Utf8SearchValues _separators;

        internal Utf8StringSpanSearchValuesSplitEnumerable(in Utf8StringSpan source, Utf8SearchValues separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the registered separator values.<br/>
        /// 登録された区切り値のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanSearchValuesSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanSearchValuesSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by any of the values held by a <see cref="Utf8SearchValues"/>.<br/>
        /// <see cref="Utf8SearchValues"/> が保持する値のいずれかで分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// The whole matched separator is consumed, so the remainder of the source starts after the separator.<br/>
        /// 一致した区切り値全体が消費されるため、残りのソースは区切り値の直後から始まります。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator : IDisposable
        {
            private readonly Utf8StringSpan _source;
            private readonly StringSplitOptions _options;
            private readonly Utf8SearchValues _separators;
            private readonly Utf8String.IndexOfAnyHelper _helper;
            private byte[] _buffer;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanSearchValuesSplitEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separators = enumerable._separators;

                var bufferLength = Utf8String.IndexOfAnyHelper.GetBufferLength(_separators.StartBytes);
                _buffer = ArrayPool<byte>.Shared.Rent(bufferLength);
                _helper = new Utf8String.IndexOfAnyHelper(_separators, _buffer.AsSpan(0, bufferLength));

                Current = default;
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
                var index = _helper.IndexOfAny(_sliced, out int matchIndex);

                while (index >= 0)
                {
                    var range = _separators.Ranges[matchIndex];
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + (range.End.Value - range.Start.Value));

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _helper.IndexOfAny(_sliced, out matchIndex);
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