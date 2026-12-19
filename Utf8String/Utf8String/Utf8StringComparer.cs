using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Provides an abstract base class for comparing <see cref="Utf8StringMemory"/>, <see cref="Utf8StringSequence"/> and <see cref="Utf8StringSpan"/> objects using various comparison rules.<br/>
    /// さまざまな比較ルールを使用して、<see cref="Utf8StringMemory"/> および <see cref="Utf8StringSequence"/> および <see cref="Utf8StringSpan"/> オブジェクトを比較するための抽象基底クラスを提供します。
    /// </summary>
    public abstract class Utf8StringComparer : IComparer, IEqualityComparer,
        IComparer<Utf8StringMemory>, IEqualityComparer<Utf8StringMemory>,
        IComparer<Utf8StringSequence>, IEqualityComparer<Utf8StringSequence>,
        IAlternateEqualityComparer<Utf8StringSpan, Utf8StringMemory>,
        IAlternateEqualityComparer<Utf8StringSpan, Utf8StringSequence>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringComparer"/> class.<br/>
        /// <see cref="Utf8StringComparer"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        protected Utf8StringComparer()
        {

        }

        /// <summary>
        /// Gets a comparer that performs ordinal (binary) comparison of UTF-8 strings.<br/>
        /// UTF-8 文字列の順序 (バイナリ) 比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer Ordinal
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerOrdinal();
                }
                return field;
            }
        }

        /// <summary>
        /// Gets a comparer that performs ordinal comparison of UTF-8 strings ignoring case.<br/>
        /// 大文字小文字を無視して UTF-8 文字列の順序比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer OrdinalIgnoreCase
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerInfo(StringComparison.OrdinalIgnoreCase);
                }
                return field;
            }
        }

        /// <summary>
        /// Gets a comparer that performs culture-independent comparison of UTF-8 strings ignoring case.<br/>
        /// 大文字小文字を無視して、カルチャに依存しない UTF-8 文字列比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer InvariantCultureIgnoreCase
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerInfo(StringComparison.InvariantCultureIgnoreCase);
                }
                return field;
            }
        }

        /// <summary>
        /// Gets a comparer that performs culture-independent comparison of UTF-8 strings.<br/>
        /// カルチャに依存しない UTF-8 文字列比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer InvariantCulture
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerInfo(StringComparison.InvariantCulture);
                }
                return field;
            }
        }

        /// <summary>
        /// Gets a comparer that performs comparison of UTF-8 strings using the current culture ignoring case.<br/>
        /// 現在のカルチャを使用して大文字小文字を無視して UTF-8 文字列比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer CurrentCultureIgnoreCase
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerInfo(StringComparison.CurrentCultureIgnoreCase);
                }
                return field;
            }
        }

        /// <summary>
        /// Gets a comparer that performs comparison of UTF-8 strings using the current culture.<br/>
        /// 現在のカルチャを使用して UTF-8 文字列比較を実行する比較子を取得します。
        /// </summary>
        public static Utf8StringComparer CurrentCulture
        {
            get
            {
                if (field is null)
                {
                    field = new Utf8StringComparerInfo(StringComparison.CurrentCulture);
                }
                return field;
            }
        }

        /// <summary>
        /// Creates a comparer with the specified <see cref="System.Globalization.CompareInfo"/> and <see cref="System.Globalization.CompareOptions"/>.<br/>
        /// 指定された <see cref="System.Globalization.CompareInfo"/> と <see cref="System.Globalization.CompareOptions"/> を使用して比較子を作成します。
        /// </summary>
        /// <param name="compareInfo">The <see cref="System.Globalization.CompareInfo"/> object to use for comparison.<br/>
        /// 比較に使用する <see cref="System.Globalization.CompareInfo"/> オブジェクト。</param>
        /// <param name="options">The <see cref="System.Globalization.CompareOptions"/> to apply during comparison.<br/>
        /// 比較中に適用する <see cref="System.Globalization.CompareOptions"/>。</param>
        /// <returns>A new <see cref="Utf8StringComparer"/> instance with the specified options.<br/>
        /// 指定されたオプションを持つ新しい <see cref="Utf8StringComparer"/> インスタンス。</returns>
        public static Utf8StringComparer Create(CompareInfo compareInfo, CompareOptions options)
        {
            return new Utf8StringComparerInfo(compareInfo, options);
        }

        /// <summary>
        /// Creates a comparer with the specified <see cref="System.Globalization.CompareInfo"/> and case sensitivity.<br/>
        /// 指定された <see cref="System.Globalization.CompareInfo"/> と大文字小文字の区別を使用して比較子を作成します。
        /// </summary>
        /// <param name="compareInfo">The <see cref="System.Globalization.CompareInfo"/> object to use for comparison.<br/>
        /// 比較に使用する <see cref="System.Globalization.CompareInfo"/> オブジェクト。</param>
        /// <param name="ignoreCase">true to ignore case; false to respect case.<br/>
        /// 大文字小文字を無視する場合は true、区別する場合は false。</param>
        /// <returns>A new <see cref="Utf8StringComparer"/> instance with the specified options.<br/>
        /// 指定されたオプションを持つ新しい <see cref="Utf8StringComparer"/> インスタンス。</returns>
        public static Utf8StringComparer Create(CompareInfo compareInfo, bool ignoreCase)
        {
            return Create(compareInfo, ignoreCase ? CompareOptions.IgnoreCase : CompareOptions.None);
        }

        /// <summary>
        /// Creates a comparer from the specified <see cref="StringComparison"/> enumeration value.<br/>
        /// 指定された <see cref="StringComparison"/> 列挙値から比較子を作成します。
        /// </summary>
        /// <param name="comparisonType">The <see cref="StringComparison"/> value that specifies the comparison rules.<br/>
        /// 比較ルールを指定する <see cref="StringComparison"/> 値。</param>
        /// <returns>A new <see cref="Utf8StringComparer"/> instance with the specified comparison type.<br/>
        /// 指定された比較タイプを持つ新しい <see cref="Utf8StringComparer"/> インスタンス。</returns>
        public static Utf8StringComparer FromComparison(StringComparison comparisonType)
        {
            return new Utf8StringComparerInfo(comparisonType);
        }

        /// <summary>
        /// Compares two objects and returns a value indicating their relative order.<br/>
        /// 2 つのオブジェクトを比較し、それらの相対順序を示す値を返します。
        /// </summary>
        /// <param name="x">The first object to compare.<br/>
        /// 比較対象の最初のオブジェクト。</param>
        /// <param name="y">The second object to compare.<br/>
        /// 比較対象の 2 番目のオブジェクト。</param>
        /// <returns>A value that indicates the relative order of <paramref name="x"/> and <paramref name="y"/>.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> の相対順序を示す値。<br/>
        /// Less than zero if <paramref name="x"/> is less than <paramref name="y"/>.<br/>
        /// Zero if <paramref name="x"/> equals <paramref name="y"/>.<br/>
        /// Greater than zero if <paramref name="x"/> is greater than <paramref name="y"/>.</returns>
        /// <exception cref="ArgumentException">The types of <paramref name="x"/> and <paramref name="y"/> do not match, or the types are not supported.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> の型が一致しないか、サポートされていない型です。</exception>
        public int Compare(object? x, object? y)
        {
            if (x is Utf8StringMemory x_memory && y is Utf8StringMemory y_memory)
            {
                return Compare(x_memory, y_memory);
            }
            if (x is Utf8StringSequence x_sequence && y is Utf8StringSequence y_sequence)
            {
                return Compare(x_sequence, y_sequence);
            }
            throw new ArgumentException("The type is invalid.", nameof(x));
        }

        /// <summary>
        /// Determines whether two objects are equal according to the comparison rule.<br/>
        /// 2 つのオブジェクトが比較ルールに従って等しいかどうかを判定します。
        /// </summary>
        /// <param name="x">The first object to compare.<br/>
        /// 比較対象の最初のオブジェクト。</param>
        /// <param name="y">The second object to compare.<br/>
        /// 比較対象の 2 番目のオブジェクト。</param>
        /// <returns>true if <paramref name="x"/> and <paramref name="y"/> are equal; otherwise, false.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> が等しい場合は true。それ以外の場合は false。</returns>
        public new bool Equals(object? x, object? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;

            if (x is Utf8StringMemory x_memory && y is Utf8StringMemory y_memory)
            {
                return Equals(x_memory, y_memory);
            }
            if (x is Utf8StringSequence x_sequence && y is Utf8StringSequence y_sequence)
            {
                return Equals(x_sequence, y_sequence);
            }
            return false;
        }

        /// <summary>
        /// Computes a hash code for the specified object.<br/>
        /// 指定されたオブジェクトのハッシュコードを計算します。
        /// </summary>
        /// <param name="obj">The object for which to compute the hash code.<br/>
        /// ハッシュコードの計算対象のオブジェクト。</param>
        /// <returns>A hash code for <paramref name="obj"/>.<br/>
        /// <paramref name="obj"/> のハッシュコード。</returns>
        /// <exception cref="ArgumentException">The type of <paramref name="obj"/> is not supported.<br/>
        /// <paramref name="obj"/> の型がサポートされていない場合。</exception>
        public int GetHashCode(object obj)
        {
            if (obj is Utf8StringMemory memory)
            {
                return GetHashCode(memory);
            }
            if (obj is Utf8StringSequence sequence)
            {
                return GetHashCode(sequence);
            }

            throw new ArgumentException("The type is invalid.", nameof(obj));
        }

        /// <summary>
        /// When overridden in a derived class, compares two <see cref="Utf8StringMemory"/> objects and returns a value indicating their relative order.<br/>
        /// 派生クラスでオーバーライドされると、2 つの <see cref="Utf8StringMemory"/> オブジェクトを比較し、それらの相対順序を示す値を返します。
        /// </summary>
        /// <param name="x">The first <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較対象の最初の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="y">The second <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較対象の 2 番目の <see cref="Utf8StringMemory"/>。</param>
        /// <returns>A value that indicates the relative order of <paramref name="x"/> and <paramref name="y"/>.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> の相対順序を示す値。<br/>
        /// Less than zero if <paramref name="x"/> is less than <paramref name="y"/>.<br/>
        /// Zero if <paramref name="x"/> equals <paramref name="y"/>.<br/>
        /// Greater than zero if <paramref name="x"/> is greater than <paramref name="y"/>.</returns>
        public abstract int Compare(Utf8StringMemory x, Utf8StringMemory y);

        /// <summary>
        /// When overridden in a derived class, determines whether two <see cref="Utf8StringMemory"/> objects are equal.<br/>
        /// 派生クラスでオーバーライドされると、2 つの <see cref="Utf8StringMemory"/> オブジェクトが等しいかどうかを判定します。
        /// </summary>
        /// <param name="x">The first <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較対象の最初の <see cref="Utf8StringMemory"/>。</param>
        /// <param name="y">The second <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較対象の 2 番目の <see cref="Utf8StringMemory"/>。</param>
        /// <returns>true if <paramref name="x"/> and <paramref name="y"/> are equal; otherwise, false.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> が等しい場合は true。それ以外の場合は false。</returns>
        public abstract bool Equals(Utf8StringMemory x, Utf8StringMemory y);

        /// <summary>
        /// When overridden in a derived class, computes a hash code for the specified <see cref="Utf8StringMemory"/>.<br/>
        /// 派生クラスでオーバーライドされると、指定された <see cref="Utf8StringMemory"/> のハッシュコードを計算します。
        /// </summary>
        /// <param name="obj">The <see cref="Utf8StringMemory"/> for which to compute the hash code.<br/>
        /// ハッシュコードの計算対象の <see cref="Utf8StringMemory"/>。</param>
        /// <returns>A hash code for <paramref name="obj"/>.<br/>
        /// <paramref name="obj"/> のハッシュコード。</returns>
        public abstract int GetHashCode([DisallowNull] Utf8StringMemory obj);

        /// <summary>
        /// When overridden in a derived class, compares two <see cref="Utf8StringSequence"/> objects and returns a value indicating their relative order.<br/>
        /// 派生クラスでオーバーライドされると、2 つの <see cref="Utf8StringSequence"/> オブジェクトを比較し、それらの相対順序を示す値を返します。
        /// </summary>
        /// <param name="x">The first <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較対象の最初の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="y">The second <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較対象の 2 番目の <see cref="Utf8StringSequence"/>。</param>
        /// <returns>A value that indicates the relative order of <paramref name="x"/> and <paramref name="y"/>.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> の相対順序を示す値。<br/>
        /// Less than zero if <paramref name="x"/> is less than <paramref name="y"/>.<br/>
        /// Zero if <paramref name="x"/> equals <paramref name="y"/>.<br/>
        /// Greater than zero if <paramref name="x"/> is greater than <paramref name="y"/>.</returns>
        public abstract int Compare(Utf8StringSequence x, Utf8StringSequence y);

        /// <summary>
        /// When overridden in a derived class, determines whether two <see cref="Utf8StringSequence"/> objects are equal.<br/>
        /// 派生クラスでオーバーライドされると、2 つの <see cref="Utf8StringSequence"/> オブジェクトが等しいかどうかを判定します。
        /// </summary>
        /// <param name="x">The first <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較対象の最初の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="y">The second <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較対象の 2 番目の <see cref="Utf8StringSequence"/>。</param>
        /// <returns>true if <paramref name="x"/> and <paramref name="y"/> are equal; otherwise, false.<br/>
        /// <paramref name="x"/> と <paramref name="y"/> が等しい場合は true。それ以外の場合は false。</returns>
        public abstract bool Equals(Utf8StringSequence x, Utf8StringSequence y);

        /// <summary>
        /// When overridden in a derived class, computes a hash code for the specified <see cref="Utf8StringSequence"/>.<br/>
        /// 派生クラスでオーバーライドされると、指定された <see cref="Utf8StringSequence"/> のハッシュコードを計算します。
        /// </summary>
        /// <param name="obj">The <see cref="Utf8StringSequence"/> for which to compute the hash code.<br/>
        /// ハッシュコードの計算対象の <see cref="Utf8StringSequence"/>。</param>
        /// <returns>A hash code for <paramref name="obj"/>.<br/>
        /// <paramref name="obj"/> のハッシュコード。</returns>
        public abstract int GetHashCode([DisallowNull] Utf8StringSequence obj);

        /// <summary>
        /// When overridden in a derived class, computes a hash code for the specified <see cref="Utf8StringSpan"/>.
        /// <br/>
        /// 派生クラスでオーバーライドされると、指定された <see cref="Utf8StringSpan"/> のハッシュコードを計算します。
        /// </summary>
        /// <param name="alternate">The <see cref="Utf8StringSpan"/> for which to compute the hash code.<br/>
        /// ハッシュコードの計算対象の <see cref="Utf8StringSpan"/>。</param>
        /// <returns>A hash code for <paramref name="alternate"/>.<br/>
        /// <paramref name="alternate"/> のハッシュコード。</returns>
        public abstract int GetHashCode(Utf8StringSpan alternate);

        /// <summary>
        /// When overridden in a derived class, determines whether a <see cref="Utf8StringSpan"/> and a <see cref="Utf8StringMemory"/> are equal.
        /// <br/>
        /// 派生クラスでオーバーライドされると、<see cref="Utf8StringSpan"/> と <see cref="Utf8StringMemory"/> が等しいかどうかを判定します。
        /// </summary>
        /// <param name="alternate">The <see cref="Utf8StringSpan"/> to compare.</param>
        /// <param name="other">The <see cref="Utf8StringMemory"/> to compare.<br/>
        /// 比較対象の <see cref="Utf8StringMemory"/> 。</param>
        /// <returns>true if <paramref name="alternate"/> and <paramref name="other"/> are equal; otherwise, false.<br/>
        /// <paramref name="alternate"/> と <paramref name="other"/> が等しい場合は true。それ以外の場合は false。</returns>
        public abstract bool Equals(Utf8StringSpan alternate, Utf8StringMemory other);

        /// <summary>
        /// When overridden in a derived class, determines whether a <see cref="Utf8StringSpan"/> and a <see cref="Utf8StringSequence"/> are equal.
        /// <br/>
        /// 派生クラスでオーバーライドされると、<see cref="Utf8StringSpan"/> と <see cref="Utf8StringSequence"/> が等しいかどうかを判定します。
        /// </summary>
        /// <param name="alternate">The <see cref="Utf8StringSpan"/> to compare.</param>
        /// <param name="other">The <see cref="Utf8StringSequence"/> to compare.<br/>
        /// 比較対象の <see cref="Utf8StringSequence"/> 。</param>
        /// <returns>true if <paramref name="alternate"/> and <paramref name="other"/> are equal; otherwise, false.<br/>
        /// <paramref name="alternate"/> と <paramref name="other"/> が等しい場合は true。それ以外の場合は false。</returns>
        public abstract bool Equals(Utf8StringSpan alternate, Utf8StringSequence other);

        /// <summary>
        /// When overridden in a derived class, creates a <see cref="Utf8StringMemory"/>  from the specified <see cref="Utf8StringSpan"/>.
        /// <br/>
        /// 派生クラスでオーバーライドされると、指定された <see cref="Utf8StringSpan"/> から <see cref="Utf8StringMemory"/>  を作成します。
        /// </summary>
        /// <param name="alternate">The <see cref="Utf8StringSpan"/> to convert.<br/>
        /// 変換対象の <see cref="Utf8StringSpan"/>。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the UTF-8 encoded data from <paramref name="alternate"/>.<br/>
        /// <paramref name="alternate"/> からの UTF-8 エンコードされたデータを含む <see cref="Utf8StringMemory"/>  。</returns>
        public Utf8StringMemory Create(Utf8StringSpan alternate)
        {
            return alternate.ToArray();
        }

        /// <summary>
        /// When overridden in a derived class, creates a <see cref="Utf8StringSequence"/> from the specified <see cref="Utf8StringSpan"/>.
        /// <br/>
        /// 派生クラスでオーバーライドされると、指定された <see cref="Utf8StringSpan"/> から <see cref="Utf8StringSequence"/> を作成します。
        /// </summary>
        /// <param name="alternate">The <see cref="Utf8StringSpan"/> to convert.<br/>
        /// 変換対象の <see cref="Utf8StringSpan"/>。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> containing the UTF-8 encoded data from <paramref name="alternate"/>.<br/>
        /// <paramref name="alternate"/> からの UTF-8 エンコードされたデータを含むバイト配列。</returns>
        Utf8StringSequence IAlternateEqualityComparer<Utf8StringSpan, Utf8StringSequence>.Create(Utf8StringSpan alternate)
        {
            return Create(alternate);
        }


        /// <summary>
        /// Provides a comparer that performs ordinal (binary) comparison of UTF-8 strings.
        /// <br/>
        /// UTF-8 文字列の順序 (バイナリ) 比較を実行する比較子を提供します。
        /// </summary>
        internal sealed class Utf8StringComparerOrdinal : Utf8StringComparer
        {
            public override int Compare(Utf8StringMemory x, Utf8StringMemory y)
            {
                return x.CompareOrdinal(y);
            }

            public override bool Equals(Utf8StringMemory x, Utf8StringMemory y)
            {
                return x.Equals(y);
            }

            public override int GetHashCode([DisallowNull] Utf8StringMemory obj)
            {
                return obj.GetHashCode();
            }

            public override int Compare(Utf8StringSequence x, Utf8StringSequence y)
            {
                return x.CompareOrdinal(y);
            }

            public override bool Equals(Utf8StringSequence x, Utf8StringSequence y)
            {
                return x.Equals(y);
            }

            public override int GetHashCode([DisallowNull] Utf8StringSequence obj)
            {
                return obj.GetHashCode();
            }

            public override int GetHashCode(Utf8StringSpan alternate)
            {
                return alternate.GetHashCode();
            }

            public override bool Equals(Utf8StringSpan alternate, Utf8StringMemory other)
            {
                return alternate.SequenceEqual(other.Span);
            }

            public override bool Equals(Utf8StringSpan alternate, Utf8StringSequence other)
            {
                return alternate.SequenceEqual(other);
            }
        }

        /// <summary>
        /// Provides a comparer that performs comparison of UTF-8 strings using specified <see cref="System.Globalization.CompareInfo"/> and <see cref="System.Globalization.CompareOptions"/>.<br/>
        /// 指定された <see cref="System.Globalization.CompareInfo"/> と <see cref="System.Globalization.CompareOptions"/> を使用して UTF-8 文字列比較を実行する比較子を提供します。
        /// </summary>
        private sealed class Utf8StringComparerInfo : Utf8StringComparer
        {
            private CompareInfo _compareInfo;
            private CompareOptions _options;

            public Utf8StringComparerInfo(CompareInfo compareInfo, CompareOptions options)
            {
                _compareInfo = compareInfo;
                _options = options;
            }

            public Utf8StringComparerInfo(StringComparison options)
            {
                (_compareInfo, _options) = options.ToCompareInfoAndOptions();
            }

            public override int Compare(Utf8StringMemory x, Utf8StringMemory y)
            {
                return x.CompareTo(y, _compareInfo, _options);
            }

            public override bool Equals(Utf8StringMemory x, Utf8StringMemory y)
            {
                return x.Equals(y, _compareInfo, _options);
            }

            public override int GetHashCode([DisallowNull] Utf8StringMemory obj)
            {
                int maxCharCount = Encoding.UTF8.GetMaxCharCount(obj.Length);
                using var chars = new AllocChars(maxCharCount, stackalloc char[AllocChars.CharsStackAllocLength]);
                int len = Encoding.UTF8.GetChars(obj.Span, chars.Span);
                return _compareInfo.GetHashCode(chars.Span.Slice(0, len), _options);
            }

            public override int Compare(Utf8StringSequence x, Utf8StringSequence y)
            {
                return x.CompareTo(y, _compareInfo, _options);
            }

            public override bool Equals(Utf8StringSequence x, Utf8StringSequence y)
            {
                return x.Equals(y, _compareInfo, _options);
            }

            public override int GetHashCode([DisallowNull] Utf8StringSequence obj)
            {
                int maxCharCount = Encoding.UTF8.GetMaxCharCount(checked((int)obj.Length));
                using var chars = new AllocChars(maxCharCount, stackalloc char[AllocChars.CharsStackAllocLength]);
                int len = Encoding.UTF8.GetChars(obj, chars.Span);
                return _compareInfo.GetHashCode(chars.Span.Slice(0, len), _options);
            }

            public override int GetHashCode(Utf8StringSpan alternate)
            {
                int maxCharCount = Encoding.UTF8.GetMaxCharCount(alternate.Length);
                using var chars = new AllocChars(maxCharCount, stackalloc char[AllocChars.CharsStackAllocLength]);
                int len = Encoding.UTF8.GetChars(alternate, chars.Span);
                return _compareInfo.GetHashCode(chars.Span.Slice(0, len), _options);
            }

            public override bool Equals(Utf8StringSpan alternate, Utf8StringMemory other)
            {
                return alternate.SequenceEqual(other.Span, _compareInfo, _options);
            }

            public override bool Equals(Utf8StringSpan alternate, Utf8StringSequence other)
            {
                return other.SequenceEqual(alternate, _compareInfo, _options);
            }
        }

    }
}
