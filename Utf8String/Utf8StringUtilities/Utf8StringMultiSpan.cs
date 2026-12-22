// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents a stack allocated container that holds up to sixteen <see cref="Utf8StringSpan"/> values.<br/>
    /// 最大 16 個の <see cref="Utf8StringSpan"/> を保持するスタック割り当てコンテナを表します。
    /// </summary>
    /// <remarks>
    /// This structure is 168 bytes on 64-bit processes: sixteen references to the spans (128 bytes), the sixteen
    /// span lengths (16 bytes), the sixteen first bytes used to prefilter separator matches (16 bytes), and
    /// <see cref="Length"/> (4 bytes) plus padding. Only the location of each UTF-8 byte sequence is held; the
    /// bytes themselves stay in the source passed to the constructor and are never copied into the structure.
    /// The 255 byte limit enforced by the constructors follows from storing each span length as a single byte,
    /// not from reserving inline storage for the strings. The container allocates no memory of its own and the
    /// total number of bytes it can describe is unbounded.<br/>
    /// この構造体のサイズは 64 ビットプロセスで 168 バイトです（スパンへの参照 16 個で 128 バイト、各スパンの長さ
    /// 16 バイト、分離候補の絞り込みに使う各スパンの先頭バイト 16 バイト、<see cref="Length"/> 4 バイト、および
    /// パディング）。保持するのは各 UTF-8 バイト列の位置だけであり、バイト列自体はコンストラクタに渡されたソース側に
    /// 留まり、構造体にはコピーされません。コンストラクタが課す 255 バイトの制限は、各スパンの長さを 1 バイトで
    /// 保存していることに由来するもので、文字列用の領域をインラインで確保していることによるものではありません。
    /// このコンテナ自身がメモリを確保することはなく、参照できる合計バイト数に上限はありません。
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public readonly ref struct Utf8StringMultiSpan
    {
        private readonly Ref _span0;
        private readonly Ref _span1;
        private readonly Ref _span2;
        private readonly Ref _span3;
        private readonly Ref _span4;
        private readonly Ref _span5;
        private readonly Ref _span6;
        private readonly Ref _span7;
        private readonly Ref _span8;
        private readonly Ref _span9;
        private readonly Ref _span10;
        private readonly Ref _span11;
        private readonly Ref _span12;
        private readonly Ref _span13;
        private readonly Ref _span14;
        private readonly Ref _span15;
        private readonly FixedBytes16 _lens;
        private readonly FixedBytes16 _startBytes;

        [InlineArray(16)]
        internal struct FixedBytes16
        {
            private byte _element0;
        }
        private ref struct Ref(ref byte r)
        {
            public readonly ref byte Reference = ref r;
        }

        internal readonly ReadOnlySpan<byte> StartBytes
        {
            get
            {
                ref readonly byte firstRef = ref MemoryMarshal.AsRef<byte>(_startBytes);
                return MemoryMarshal.CreateReadOnlySpan(in firstRef, Length);
            }
        }

        /// <summary>
        /// Gets the number of spans held by this instance.<br/>
        /// このインスタンスが保持するスパンの数。
        /// </summary>
        public readonly int Length { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from one UTF-8 string span.<br/>
        /// 1 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="span0"/> is empty.<br/>
        /// <paramref name="span0"/> が空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="span0"/> is longer than 255 bytes.<br/>
        /// <paramref name="span0"/> の長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(in Utf8StringSpan span0)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));

            Length = 1;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;

            _span1 = new Ref(ref Unsafe.NullRef<byte>());
            _span2 = new Ref(ref Unsafe.NullRef<byte>());
            _span3 = new Ref(ref Unsafe.NullRef<byte>());
            _span4 = new Ref(ref Unsafe.NullRef<byte>());
            _span5 = new Ref(ref Unsafe.NullRef<byte>());
            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from two UTF-8 string spans.<br/>
        /// 2 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(in Utf8StringSpan span0, in Utf8StringSpan span1)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));

            Length = 2;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;

            _span2 = new Ref(ref Unsafe.NullRef<byte>());
            _span3 = new Ref(ref Unsafe.NullRef<byte>());
            _span4 = new Ref(ref Unsafe.NullRef<byte>());
            _span5 = new Ref(ref Unsafe.NullRef<byte>());
            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from three UTF-8 string spans.<br/>
        /// 3 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));

            Length = 3;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;

            _span3 = new Ref(ref Unsafe.NullRef<byte>());
            _span4 = new Ref(ref Unsafe.NullRef<byte>());
            _span5 = new Ref(ref Unsafe.NullRef<byte>());
            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from four UTF-8 string spans.<br/>
        /// 4 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));

            Length = 4;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;

            _span4 = new Ref(ref Unsafe.NullRef<byte>());
            _span5 = new Ref(ref Unsafe.NullRef<byte>());
            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from five UTF-8 string spans.<br/>
        /// 5 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));

            Length = 5;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;

            _span5 = new Ref(ref Unsafe.NullRef<byte>());
            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from six UTF-8 string spans.<br/>
        /// 6 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));

            Length = 6;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;

            _span6 = new Ref(ref Unsafe.NullRef<byte>());
            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from seven UTF-8 string spans.<br/>
        /// 7 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));

            Length = 7;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;

            _span7 = new Ref(ref Unsafe.NullRef<byte>());
            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from eight UTF-8 string spans.<br/>
        /// 8 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));

            Length = 8;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;

            _span8 = new Ref(ref Unsafe.NullRef<byte>());
            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from nine UTF-8 string spans.<br/>
        /// 9 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));

            Length = 9;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;

            _span9 = new Ref(ref Unsafe.NullRef<byte>());
            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from ten UTF-8 string spans.<br/>
        /// 10 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));

            Length = 10;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;

            _span10 = new Ref(ref Unsafe.NullRef<byte>());
            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from eleven UTF-8 string spans.<br/>
        /// 11 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));

            Length = 11;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;

            _span11 = new Ref(ref Unsafe.NullRef<byte>());
            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from twelve UTF-8 string spans.<br/>
        /// 12 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10, in Utf8StringSpan span11)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span11.Length, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span11.Length, 255, nameof(span11));

            Length = 12;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;
            _lens[11] = (byte)span11.Length;
            _span11 = new Ref(ref MemoryMarshal.GetReference<byte>(span11));
            _startBytes[11] = _span11.Reference;

            _span12 = new Ref(ref Unsafe.NullRef<byte>());
            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from thirteen UTF-8 string spans.<br/>
        /// 13 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10, in Utf8StringSpan span11,
            in Utf8StringSpan span12)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span11.Length, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span11.Length, 255, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span12.Length, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span12.Length, 255, nameof(span12));

            Length = 13;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;
            _lens[11] = (byte)span11.Length;
            _span11 = new Ref(ref MemoryMarshal.GetReference<byte>(span11));
            _startBytes[11] = _span11.Reference;
            _lens[12] = (byte)span12.Length;
            _span12 = new Ref(ref MemoryMarshal.GetReference<byte>(span12));
            _startBytes[12] = _span12.Reference;

            _span13 = new Ref(ref Unsafe.NullRef<byte>());
            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from fourteen UTF-8 string spans.<br/>
        /// 14 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10, in Utf8StringSpan span11,
            in Utf8StringSpan span12, in Utf8StringSpan span13)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span11.Length, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span11.Length, 255, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span12.Length, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span12.Length, 255, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span13.Length, nameof(span13));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span13.Length, 255, nameof(span13));

            Length = 14;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;
            _lens[11] = (byte)span11.Length;
            _span11 = new Ref(ref MemoryMarshal.GetReference<byte>(span11));
            _startBytes[11] = _span11.Reference;
            _lens[12] = (byte)span12.Length;
            _span12 = new Ref(ref MemoryMarshal.GetReference<byte>(span12));
            _startBytes[12] = _span12.Reference;
            _lens[13] = (byte)span13.Length;
            _span13 = new Ref(ref MemoryMarshal.GetReference<byte>(span13));
            _startBytes[13] = _span13.Reference;

            _span14 = new Ref(ref Unsafe.NullRef<byte>());
            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from fifteen UTF-8 string spans.<br/>
        /// 15 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10, in Utf8StringSpan span11,
            in Utf8StringSpan span12, in Utf8StringSpan span13, in Utf8StringSpan span14)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span11.Length, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span11.Length, 255, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span12.Length, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span12.Length, 255, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span13.Length, nameof(span13));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span13.Length, 255, nameof(span13));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span14.Length, nameof(span14));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span14.Length, 255, nameof(span14));

            Length = 15;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;
            _lens[11] = (byte)span11.Length;
            _span11 = new Ref(ref MemoryMarshal.GetReference<byte>(span11));
            _startBytes[11] = _span11.Reference;
            _lens[12] = (byte)span12.Length;
            _span12 = new Ref(ref MemoryMarshal.GetReference<byte>(span12));
            _startBytes[12] = _span12.Reference;
            _lens[13] = (byte)span13.Length;
            _span13 = new Ref(ref MemoryMarshal.GetReference<byte>(span13));
            _startBytes[13] = _span13.Reference;
            _lens[14] = (byte)span14.Length;
            _span14 = new Ref(ref MemoryMarshal.GetReference<byte>(span14));
            _startBytes[14] = _span14.Reference;

            _span15 = new Ref(ref Unsafe.NullRef<byte>());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMultiSpan"/> structure from sixteen UTF-8 string spans.<br/>
        /// 16 個の UTF-8 文字列スパンから新しい <see cref="Utf8StringMultiSpan"/> インスタンスを初期化します。
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is empty.<br/>
        /// いずれかのスパンが空の場合にスローされます。</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any of the spans is longer than 255 bytes.<br/>
        /// いずれかのスパンの長さが 255 バイトを超える場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public Utf8StringMultiSpan(
            in Utf8StringSpan span0, in Utf8StringSpan span1, in Utf8StringSpan span2, in Utf8StringSpan span3,
            in Utf8StringSpan span4, in Utf8StringSpan span5, in Utf8StringSpan span6, in Utf8StringSpan span7,
            in Utf8StringSpan span8, in Utf8StringSpan span9, in Utf8StringSpan span10, in Utf8StringSpan span11,
            in Utf8StringSpan span12, in Utf8StringSpan span13, in Utf8StringSpan span14, in Utf8StringSpan span15)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span0.Length, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span0.Length, 255, nameof(span0));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span1.Length, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span1.Length, 255, nameof(span1));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span2.Length, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span2.Length, 255, nameof(span2));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span3.Length, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span3.Length, 255, nameof(span3));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span4.Length, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span4.Length, 255, nameof(span4));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span5.Length, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span5.Length, 255, nameof(span5));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span6.Length, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span6.Length, 255, nameof(span6));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span7.Length, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span7.Length, 255, nameof(span7));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span8.Length, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span8.Length, 255, nameof(span8));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span9.Length, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span9.Length, 255, nameof(span9));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span10.Length, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span10.Length, 255, nameof(span10));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span11.Length, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span11.Length, 255, nameof(span11));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span12.Length, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span12.Length, 255, nameof(span12));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span13.Length, nameof(span13));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span13.Length, 255, nameof(span13));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span14.Length, nameof(span14));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span14.Length, 255, nameof(span14));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span15.Length, nameof(span15));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(span15.Length, 255, nameof(span15));

            Length = 16;
            _lens = default;
            _startBytes = default;

            _lens[0] = (byte)span0.Length;
            _span0 = new Ref(ref MemoryMarshal.GetReference<byte>(span0));
            _startBytes[0] = _span0.Reference;
            _lens[1] = (byte)span1.Length;
            _span1 = new Ref(ref MemoryMarshal.GetReference<byte>(span1));
            _startBytes[1] = _span1.Reference;
            _lens[2] = (byte)span2.Length;
            _span2 = new Ref(ref MemoryMarshal.GetReference<byte>(span2));
            _startBytes[2] = _span2.Reference;
            _lens[3] = (byte)span3.Length;
            _span3 = new Ref(ref MemoryMarshal.GetReference<byte>(span3));
            _startBytes[3] = _span3.Reference;
            _lens[4] = (byte)span4.Length;
            _span4 = new Ref(ref MemoryMarshal.GetReference<byte>(span4));
            _startBytes[4] = _span4.Reference;
            _lens[5] = (byte)span5.Length;
            _span5 = new Ref(ref MemoryMarshal.GetReference<byte>(span5));
            _startBytes[5] = _span5.Reference;
            _lens[6] = (byte)span6.Length;
            _span6 = new Ref(ref MemoryMarshal.GetReference<byte>(span6));
            _startBytes[6] = _span6.Reference;
            _lens[7] = (byte)span7.Length;
            _span7 = new Ref(ref MemoryMarshal.GetReference<byte>(span7));
            _startBytes[7] = _span7.Reference;
            _lens[8] = (byte)span8.Length;
            _span8 = new Ref(ref MemoryMarshal.GetReference<byte>(span8));
            _startBytes[8] = _span8.Reference;
            _lens[9] = (byte)span9.Length;
            _span9 = new Ref(ref MemoryMarshal.GetReference<byte>(span9));
            _startBytes[9] = _span9.Reference;
            _lens[10] = (byte)span10.Length;
            _span10 = new Ref(ref MemoryMarshal.GetReference<byte>(span10));
            _startBytes[10] = _span10.Reference;
            _lens[11] = (byte)span11.Length;
            _span11 = new Ref(ref MemoryMarshal.GetReference<byte>(span11));
            _startBytes[11] = _span11.Reference;
            _lens[12] = (byte)span12.Length;
            _span12 = new Ref(ref MemoryMarshal.GetReference<byte>(span12));
            _startBytes[12] = _span12.Reference;
            _lens[13] = (byte)span13.Length;
            _span13 = new Ref(ref MemoryMarshal.GetReference<byte>(span13));
            _startBytes[13] = _span13.Reference;
            _lens[14] = (byte)span14.Length;
            _span14 = new Ref(ref MemoryMarshal.GetReference<byte>(span14));
            _startBytes[14] = _span14.Reference;
            _lens[15] = (byte)span15.Length;
            _span15 = new Ref(ref MemoryMarshal.GetReference<byte>(span15));
            _startBytes[15] = _span15.Reference;
        }

        /// <summary>
        /// Gets the span at the specified position.<br/>
        /// 指定された位置のスパンを取得します。
        /// </summary>
        /// <param name="index">
        /// The zero-based position of the span to get.<br/>
        /// 取得するスパンの 0 から始まる位置。
        /// </param>
        /// <exception cref="IndexOutOfRangeException"/>
        public Utf8StringSpan this[int index]
        {
            get
            {
                if ((uint)index >= (uint)Length)
                    throw new IndexOutOfRangeException();

                ref Ref firstRef = ref Unsafe.AsRef(in _span0);
                ref var targetRef = ref Unsafe.Add(ref firstRef, index);
                return MemoryMarshal.CreateReadOnlySpan(in targetRef.Reference, _lens[index]);
            }
        }
    }
}
