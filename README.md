# Utf8String

*A high-performance .NET 10 library for handling UTF-8 text directly — no UTF-16 `string` round-trip.*
*UTF-8 をそのまま文字列として扱う、高性能な .NET 10 ライブラリ。*

`Utf8String` wraps `ReadOnlySpan<byte>`, `ReadOnlyMemory<byte>` and `ReadOnlySequence<byte>` as
first-class strings that you can search, compare, trim, split and format. Because the data stays UTF-8
end to end, hot paths that read from sockets, pipes, files or serializers avoid the encode/decode cost
of `string`.

`Utf8String` は `ReadOnlySpan<byte>` / `ReadOnlyMemory<byte>` / `ReadOnlySequence<byte>` を、
検索・比較・トリミング・分割・整形が可能な「文字列」として扱えるようにするライブラリです。
データを一貫して UTF-8 のまま扱うため、ソケット・パイプ・ファイル・シリアライザなどから
読み込む処理で `string` との間のエンコード/デコードのコストを避けられます。

**[English](#english)** · **[日本語](#日本語)**

---

# English

## Contents

1. [Why](#1-why)
2. [Installation](#2-installation)
3. [Quick start](#3-quick-start)
4. [Choosing a type](#4-choosing-a-type)
5. [Creating values and interop](#5-creating-values-and-interop)
6. [Operations reference](#6-operations-reference)
7. [Formatting](#7-formatting)
8. [Format specifiers](#8-format-specifiers)
9. [Comparers and dictionary lookups](#9-comparers-and-dictionary-lookups)
10. [Builders](#10-builders)
11. [Enumerating bytes, chars and runes](#11-enumerating-bytes-chars-and-runes)
12. [UTF-8 validation](#12-utf-8-validation)
13. [Performance guidance](#13-performance-guidance)
14. [Gotchas](#14-gotchas)
15. [Repository layout](#15-repository-layout)
16. [Building and testing](#16-building-and-testing)
17. [License](#17-license)

---

## 1. Why

.NET's `string` is UTF-16. Whenever a UTF-8 byte buffer needs to be inspected you normally pay for a
decode into `string`, and then again to encode the result back. `Utf8String` removes both steps.

| Without `Utf8String` | With `Utf8String` |
| --- | --- |
| `Encoding.UTF8.GetString(bytes).StartsWith("GET ")` | `span.StartsWith("GET "u8, StringComparison.Ordinal)` |
| decode → `Substring` → re-encode | `Slice(...)` — no allocation |
| `string` keys, allocated per dictionary lookup | `Utf8StringMemory` keys looked up with a stack `Utf8StringSpan` |

Use it where you already have (or can produce) UTF-8 bytes: `System.IO.Pipelines`, `Socket` receives,
`Stream.Read(Span<byte>)`, `Utf8JsonReader`, memory-mapped files, protocol parsers, log shippers, and
any tight loop where `Encoding.UTF8.GetString` shows up in a profile.

Skip it when you only handle a handful of strings — plain `string` is simpler and fast enough there.

## 2. Installation

```bash
dotnet add package YuuSaku.Text.Utf8String
```

| | |
| --- | --- |
| Package | `YuuSaku.Text.Utf8String` |
| Target framework | `net10.0` |
| Namespace | `YuuSaku.Text` |
| License | MIT |

```csharp
using YuuSaku.Text;
```

## 3. Quick start

```csharp
using YuuSaku.Text;

Utf8StringMemory hello = Utf8String.Convert("Hello, World!");

Console.WriteLine(hello.ToString());   // "Hello, World!"
Console.WriteLine(hello.Length);       // 13
Console.WriteLine(hello.IsEmpty);      // False

// Search without ever creating a string
int index = hello.IndexOf((byte)'W');                              // 7
bool ok = hello.StartsWith("Hello"u8, StringComparison.Ordinal);   // True

// Slice without allocating
Utf8StringMemory world = hello.Slice(7, 5);                        // "World"
```

## 4. Choosing a type

There are three interchangeable string values. Choose by **where the bytes live**, not by the operation
you want — the operation set is (almost) identical on all three.

| Type | Wraps | Declaration | Use it when |
| --- | --- | --- | --- |
| `Utf8StringSpan` | `ReadOnlySpan<byte>` | `readonly ref struct` | Stack / scratch work. Zero-allocation parsing, request-line handling, hot loops. |
| `Utf8StringMemory` | `ReadOnlyMemory<byte>` | `readonly struct` | Heap data you need to keep: fields, collections, dictionary keys, `async` methods. |
| `Utf8StringSequence` | `ReadOnlySequence<byte>` | `readonly struct` | Data split across segments: `PipeReader`, builder output, very large buffers. |

Notes:

* `Utf8StringSpan` is a **`ref struct`** — it cannot be a field, boxed, captured by a lambda or iterator,
  or used across `await`. Use `Utf8StringMemory` instead.
* `Utf8StringSequence.Length` is `long`; the other two are `int`.
* `Utf8StringSequence` has no indexer and no `AsSpan()`; use `FirstSpan`, `Slice` or `ToArray()`.

Conversions between them are cheap and explicit:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringSpan span = text.Span;             // view, no copy
Utf8StringSequence sequence = text.Sequence; // view, no copy

ReadOnlyMemory<byte> memory = text;          // implicit
ReadOnlySpan<byte> raw = text.AsSpan();      // implicit
byte[] array = text.ToArray();               // copies
```

## 5. Creating values and interop

All three types accept the standard BCL byte containers through constructors and implicit conversions.

| From | → `Utf8StringSpan` | → `Utf8StringMemory` | → `Utf8StringSequence` |
| --- | :---: | :---: | :---: |
| `ReadOnlySpan<byte>` | implicit | — | — |
| `Span<byte>` | implicit | — | — |
| `ReadOnlyMemory<byte>` | implicit | implicit | implicit |
| `Memory<byte>` | implicit | implicit | implicit |
| `byte[]` | implicit | implicit | implicit |
| `ReadOnlySequence<byte>` | — | — | implicit |
| `Utf8StringMemory` | implicit | — | implicit |
| `Utf8StringSpan` | — | via `ToMemory()` | via `new Utf8StringSequence(...)` |

```csharp
using System.Text;
using YuuSaku.Text;

Utf8StringMemory a = Utf8String.Convert("Hello");         // from string
Utf8StringMemory b = Encoding.UTF8.GetBytes("こんにちは"); // from byte[]
Utf8StringMemory c = "Hello"u8.ToArray();                 // from a UTF-8 literal

Span<byte> buffer = stackalloc byte[64];
Utf8StringSpan stackString = new(buffer);                 // stack scratch space
stackString = stackString.Slice(0, 5);
```

> `"literal"u8` produces `ReadOnlySpan<byte>`, which converts to `Utf8StringSpan` — **not** to
> `Utf8StringMemory`. For a `Utf8StringMemory`, use `Utf8String.Convert("literal")` or
> `"literal"u8.ToArray()`.

## 6. Operations reference

Every operation exists on all three types unless the table says otherwise.

| Category | Methods | `Span` | `Memory` | `Sequence` | Result |
| --- | --- | :---: | :---: | :---: | --- |
| Search | `IndexOf`, `LastIndexOf` | ✅ | ✅ | ✅ | `int` |
| Search any | `IndexOfAny`, `LastIndexOfAny` | ✅ | ✅ | ✅ | `int` |
| Contains | `Contains` | ✅ | ✅ | ✅ | `bool` |
| Prefix any | `StartsWithAny`, `StartsWithAnyIndex` | ✅ | ✅ | ✅ | `bool` / `int` |
| Suffix any | `EndsWithAny`, `EndsWithAnyIndex` | ✅ | ✅ | ✅ | `bool` / `int` |
| Prefix / suffix | `StartsWith`, `EndsWith` | ✅ | ✅ | ✅ | `bool` |
| Trim | `Trim`, `TrimStart`, `TrimEnd` | ✅ | ✅ | ✅ | same type |
| Trim affix | `TrimPrefix`, `TrimSuffix` | ✅ | ✅ | ✅ | same type |
| Split (`foreach`) | `Split`, `SplitAny` | ✅ | ✅ | ✅ | `ref struct` enumerator of `Utf8StringSpan` / `Utf8StringMemory` / `Utf8StringSequence` |
| Split (LINQ) | `SplitEnumerable`, `SplitAnyEnumerable` | ❌ | ✅ | ✅ | `IEnumerable<Utf8StringMemory>` / `IEnumerable<Utf8StringSequence>` |
| Pad | `PadLeft`, `PadRight` | ✅ | ✅ | ✅ | same type |
| Slice | `Slice(int, int)`, `Slice(Range)`, `this[Range]` | ✅ | ✅ | ✅ | same type |
| Copy out | `CopyTo`, `TryCopyTo` | ✅ | ✅ | ✅ | `void` / `bool` |
| Rune count | `RuneCount` | ✅ | ✅ | ✅ | `int` |
| Replace | `Replace` | ✅ | ✅ | ✅ | `Utf8StringSequence` |
| Case | `AsciiToUpper`, `AsciiToLower` | ✅ | ✅ | ✅ | `Utf8StringMemory` |
| Null check | `IsNullOrEmpty`, `IsNullOrWhiteSpace` | ✅ | ✅ | ✅ | `bool` |
| Compare | `CompareOrdinal`, `CompareTo`, `Equals` | ✅ | ✅ | ✅ | `int` / `bool` |
| Format | `TryFormat(Span<byte>, …)`, `TryFormat(Span<char>, …)` | ✅ | ✅ | ✅ | `bool` |

### Search

`IndexOf` / `LastIndexOf` accept `byte`, `char` or `Rune` ordinally, or another UTF-8 string value with
an explicit `StringComparison`:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

int byteIndex = text.IndexOf((byte)'W');   // 7
int charIndex = text.IndexOf(',');         // 5
int runeIndex = text.IndexOf('!');         // 12
int last = text.LastIndexOf((byte)'l');    // 10

int ordinal = text.IndexOf(Utf8String.Convert("World"), StringComparison.Ordinal);               // 7
int ignoreCase = text.IndexOf(Utf8String.Convert("WORLD"), StringComparison.OrdinalIgnoreCase);   // 7

bool contains = text.Contains(Utf8String.Convert("World"));   // True (ordinal)
```

The `out int matchLength` overloads report how many bytes the match consumed — handy when a
culture-sensitive match differs in length from the pattern:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

int index = text.IndexOf(Utf8String.Convert("WORLD"), out int matchLength, StringComparison.OrdinalIgnoreCase);
// index = 7, matchLength = 5
```

`IndexOfAny` / `LastIndexOfAny` accept a `Utf8SearchValues` instance. Build it once and reuse it:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8SearchValues separators = new(',', ';', ' ');
int position = text.IndexOfAny(separators);   // 5

Utf8SearchValues words = new(Utf8String.Convert("World"), Utf8String.Convert("C#"));
int word = text.IndexOfAny(words);            // 7
```

`Utf8StringMultiSpan` is the stack-only alternative. Hand it up to 16 `"…"u8` literals directly: it keeps
a reference per value rather than the bytes themselves, so nothing is built or copied.

```csharp
Utf8StringSpan request = "GET /index.html HTTP/1.1"u8;

Utf8StringMultiSpan targets = new("POST"u8, "HTTP/1.1"u8, "/index.html"u8);

int hit = request.IndexOfAny(targets);   // 4 → "/index.html"
```

`Utf8StringMemory` and `Utf8StringSequence` take the same argument, and the result is the byte offset of
whichever value matches first (`long` on `Utf8StringSequence`). No value may be longer than 255 bytes,
because each length is stored as a single byte.

```csharp
Utf8StringMemory text = Utf8String.Convert("the quick brown fox");
Utf8StringSequence sequence = text;

Utf8StringMultiSpan animals = new("cat"u8, "fox"u8, "dog"u8);

int memoryHit = text.IndexOfAny(animals);         // 16
long sequenceHit = sequence.IndexOfAny(animals);  // 16
```


`Contains` follows the same shape as `IndexOf`: it is ordinal when given no comparison, and accepts a
`StringComparison`, or a `CompareInfo` together with `CompareOptions`:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

text.Contains("llo"u8);                                                  // True  (ordinal)
text.Contains("world"u8, StringComparison.OrdinalIgnoreCase);             // True
text.Contains("WORLD"u8, StringComparison.Ordinal);                       // False
text.Contains("llo"u8, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.None);   // True
```

### Prefix and suffix

```csharp
Utf8StringMemory request = Utf8String.Convert("GET /index.html HTTP/1.1");

bool isGet = request.StartsWith("GET "u8, StringComparison.Ordinal);   // True
bool isHttp = request.EndsWith("1.1"u8, StringComparison.Ordinal);     // True
bool firstByte = request.StartsWith((byte)'G');                        // True

// Which of several prefixes matched? Returns the array index, or -1.
int matched = request.StartsWithAnyIndex(
	[Utf8String.Convert("GET "), Utf8String.Convert("POST ")],
	StringComparison.Ordinal);                                        // 0
```

`StartsWith` / `EndsWith` also provide ordinal overloads that take no `StringComparison` argument, so
the common case reads naturally:

```csharp
bool isGet = request.StartsWith("GET "u8);                        // True (ordinal)
bool isHttp = request.EndsWith("1.1"u8);                          // True (ordinal)
bool same = request.StartsWith(Utf8String.Convert("GET "));        // True (ordinal)
```

`StartsWithAny` / `EndsWithAny` answer the yes/no question; the `…AnyIndex` forms report *which* entry
matched (`-1` when none did). The `…AnyIndex` methods require an explicit `StringComparison`.

```csharp
Utf8StringMemory[] methods = [Utf8String.Convert("GET "), Utf8String.Convert("POST ")];

bool isKnown = request.StartsWithAny(methods);                     // True
int which = request.StartsWithAnyIndex(methods, StringComparison.Ordinal);   // 0

Utf8StringMemory file = Utf8String.Convert("report.csv");
Utf8StringMemory[] extensions = [Utf8String.Convert(".csv"), Utf8String.Convert(".tsv")];

bool isData = file.EndsWithAny(extensions);                        // True
int kind = file.EndsWithAnyIndex(extensions, StringComparison.Ordinal);      // 0
```

### Trim

`Trim*` overloads accept nothing (whitespace), `char` / `Rune`, a `Utf8StringMemory` affix, a
`Utf8SearchValues` set, or several values at once.

```csharp
Utf8StringMemory padded = Utf8String.Convert("  Hello, World!  ");

Utf8StringMemory trimmed = padded.Trim();       // "Hello, World!"
Utf8StringMemory start = padded.TrimStart();    // "Hello, World!  "
Utf8StringMemory end = padded.TrimEnd();        // "  Hello, World!"

Utf8StringMemory quoted = Utf8String.Convert("\"Hello, World!\"");
Utf8StringMemory unquoted = quoted.Trim('"');   // "Hello, World!"

// TrimPrefix / TrimSuffix remove whole strings, not character sets
Utf8StringMemory path = Utf8String.Convert("/api/users");
Utf8StringMemory tail = path.TrimPrefix("/api"u8);     // "/users"
Utf8StringMemory head = path.TrimSuffix("/users"u8);   // "/api"
```

A single affix is accepted directly — no `Utf8String.Convert` wrapper and no `.ToArray()` copy is needed.
Passing several affixes at once still uses `params ReadOnlySpan<Utf8StringMemory>`:

```csharp
Utf8StringMemory namespaced = Utf8String.Convert("System.Text.Json");
Utf8StringMemory bare = namespaced.TrimPrefix("System."u8);   // "Text.Json"
```

### Padding

`PadLeft` / `PadRight` grow the value to `totalWidth` **bytes** using a single padding byte (a space by
default). When the value is already wide enough the source is returned unchanged for
`Utf8StringSequence`; `Utf8StringSpan` and `Utf8StringMemory` allocate a new buffer.

```csharp
Utf8StringMemory cell = Utf8String.Convert("42");

Utf8StringMemory left = cell.PadLeft(6);              // "    42"
Utf8StringMemory right = cell.PadRight(6, (byte)'.'); // "42...."
```

### Slicing and ranges

All three types accept a `Range`, including from-the-end indexes, and slicing never copies bytes:

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringMemory greeting = text[..5];        // "Hello"
Utf8StringMemory subject = text[7..];         // "World!"
Utf8StringMemory tail = text[^6..^1];         // "World"
Utf8StringMemory same = text.Slice(..);       // the whole value
```

`Utf8StringSequence` accepts the same syntax and keeps its `Slice(long start, long length)` overload for
offsets that do not fit in an `int`:

```csharp
Utf8StringSequence seq = Encoding.UTF8.GetBytes("Hello, World!");

Utf8StringSequence part = seq[7..];           // "World!"
Utf8StringSequence byLong = seq.Slice(7L, 6L); // long offsets
```

### Counting runes

`Length` is always a byte count. `RuneCount` decodes just enough to count characters without allocating:

```csharp
Utf8StringMemory emoji = Utf8String.Convert("😀abc");

emoji.Length;      // 7 bytes
emoji.RuneCount;   // 4 runes
```

An invalid or truncated sequence counts as one rune, matching `EnumerateRunes(replaceInvalidSequences: true)`.

### Split

`Split` and `SplitAny` return **lazy enumerators**, not arrays, so splitting allocates nothing up front.
Every one of them is a `ref struct`: fast and allocation-free in a `foreach`, but it does not implement
`IEnumerable<T>`, so **LINQ is not available on them**. When you need LINQ, use the parallel pair
`SplitEnumerable` / `SplitAnyEnumerable`, which returns a plain `IEnumerable<T>` instead.

| API | Returns | Usable with |
| --- | --- | --- |
| `Split`, `SplitAny` | `ref struct` enumerator | `foreach` only |
| `SplitEnumerable`, `SplitAnyEnumerable` | `IEnumerable<Utf8StringMemory>` / `IEnumerable<Utf8StringSequence>` | `foreach` **and** LINQ |

Each item keeps the type of its source — `Utf8StringSpan` yields `Utf8StringSpan`, `Utf8StringMemory`
yields `Utf8StringMemory` and `Utf8StringSequence` yields `Utf8StringSequence` — so a stack-only parse
never leaves the stack.

```csharp
Utf8StringMemory csv = Utf8String.Convert("apple,banana,cherry");

foreach (Utf8StringMemory field in csv.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
{
	Console.WriteLine(field.ToString());   // apple / banana / cherry
}

Utf8StringMemory mixed = Utf8String.Convert("apple,banana;cherry orange");
Utf8SearchValues separators = new(',', ';', ' ');

foreach (Utf8StringMemory field in mixed.SplitAny(separators))
{
	Console.WriteLine(field.ToString());   // apple / banana / cherry / orange
}
```

`SplitEnumerable` and `SplitAnyEnumerable` take exactly the same separators and options as their
`foreach`-only counterparts; they are the way to feed a split into LINQ:

```csharp
Utf8StringMemory csv = Utf8String.Convert("apple,banana,cherry");

string[] upper = csv.SplitEnumerable((byte)',', StringSplitOptions.RemoveEmptyEntries)
					.Select(field => field.ToString().ToUpperInvariant())
					.ToArray();                       // APPLE / BANANA / CHERRY

int count = csv.SplitEnumerable((byte)',').Count();   // 3
```

The pieces are handed out as `Utf8StringMemory` / `Utf8StringSequence` values through the generic
`IEnumerator<T>`, so nothing is boxed per element and the split no longer has to be materialized into an
intermediate array or `List<T>` just to make it enumerable. A `foreach` over `Split` / `SplitAny` stays
completely allocation-free, which is why it remains the default choice.

| Source | `Split` separators | `SplitAny` separators | Items |
| --- | --- | --- | --- |
| `Utf8StringMemory`, `Utf8StringSequence` | `byte`, `char`, `Rune`, `Utf8StringSpan` | `ReadOnlySpan<byte>`, `ReadOnlySpan<char>`, `ReadOnlySpan<Rune>`, `Utf8StringMultiSpan`, `Utf8SearchValues` | `Utf8StringMemory`, `Utf8StringSequence` |
| `Utf8StringSpan` | `byte`, `char`, `Rune`, `Utf8StringSpan` | `ReadOnlySpan<byte>`, `ReadOnlySpan<char>`, `ReadOnlySpan<Rune>`, `Utf8StringMultiSpan`, `Utf8SearchValues` | `Utf8StringSpan` |

All of them take `StringSplitOptions`; `RemoveEmptyEntries` and `TrimEntries` are both honoured.

`SplitEnumerable` / `SplitAnyEnumerable` accept the same separators, with one exception: their
multi-character separator is a `Utf8StringMemory`, not a `Utf8StringSpan`, because the LINQ sequence is a
class and a class cannot hold a `ref struct` field. A `Utf8StringMemory` converts implicitly to
`Utf8StringSpan`, so a separator that works with `SplitEnumerable` also works with `Split` — but not the
other way round: `SplitEnumerable` will not take a `"…"u8` literal, so pass it `Utf8String.Convert("::")`
or a `byte[]`.

The `Utf8StringSpan` separator sets are byte-shaped because a `ReadOnlySpan<Utf8StringSpan>` cannot exist
— a `ref struct` cannot be a type argument. `Utf8StringMultiSpan` fills that gap: it holds up to 16
`Utf8StringSpan` separators inline, the stack-only equivalent of a `ReadOnlySpan<Utf8StringMemory>`.

```csharp
Utf8StringSpan text = "apple,banana;cherry"u8;

foreach (Utf8StringSpan field in text.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
{
	Console.WriteLine(field.ToString());   // apple / banana;cherry
}

foreach (Utf8StringSpan field in text.SplitAny(new Utf8StringMultiSpan(","u8, ";"u8)))
{
	Console.WriteLine(field.ToString());   // apple / banana / cherry
}
```

Separators are not limited to single characters — pass any mix of `"…"u8` literals, up to 16 of them:

```csharp
Utf8StringSpan row = "apple;banana::cherry||date"u8;

Utf8StringMultiSpan separators = new(";"u8, "::"u8, "||"u8);

foreach (Utf8StringSpan field in row.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries))
{
	Console.WriteLine(field.ToString());   // apple / banana / cherry / date
}
```

`StringSplitOptions` applies as usual, so `TrimEntries` also cleans up padding around a multi-character
separator:

```csharp
Utf8StringSpan list = "red , green::blue"u8;

foreach (Utf8StringSpan field in list.SplitAny(new Utf8StringMultiSpan(" , "u8, "::"u8), StringSplitOptions.TrimEntries))
{
	Console.WriteLine(field.ToString());   // red / green / blue
}
```

The whole matched separator is consumed. When several values match at the same position, the one listed
**first** in the set wins, so put `"::"` before `":"` if you want both in one set.

Every split enumerator is a `ref struct`, so `Split` / `SplitAny` are `foreach`-only on all three types.
For LINQ use `SplitEnumerable` / `SplitAnyEnumerable`, which exist on `Utf8StringMemory` and
`Utf8StringSequence` because those keep their bytes off the stack. There is deliberately no
`Utf8StringSpan` version: `Utf8StringSpan` is a `ref struct` and cannot be a type argument, so
`IEnumerable<Utf8StringSpan>` cannot exist. If a `foreach` really is not enough for a stack-only parse,
collect the pieces you need as you go, or start from a `Utf8StringMemory`.

The `ReadOnlySpan<byte>` / `ReadOnlySpan<char>` / `ReadOnlySpan<Rune>` overloads of `SplitAnyEnumerable`
are `scoped`: the lazy sequence keeps the separator span, so the separator buffer must stay alive at
least as long as the sequence does. Prefer a `Utf8SearchValues` for reused separators, and never hand
`SplitAnyEnumerable` a `stackalloc` span.

### Replace and case conversion

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringSequence replaced = text.Replace(
	Utf8String.Convert("World").Span,
	Utf8String.Convert("C#").Span);
Console.WriteLine(replaced.ToString());    // "Hello, C#!"

Utf8StringMemory upper = text.AsciiToUpper();   // "HELLO, WORLD!"
Utf8StringMemory lower = text.AsciiToLower();   // "hello, world!"
```

`AsciiToUpper` / `AsciiToLower` only touch ASCII ranges (fast and culture-free) and always allocate a new
`Utf8StringMemory`.

### Join

```csharp
Utf8StringMemory[] parts =
[
	Utf8String.Convert("apple"),
	Utf8String.Convert("banana"),
	Utf8String.Convert("cherry"),
];

Utf8StringSequence joined = Utf8String.Join(", "u8, parts);
Console.WriteLine(joined.ToString());      // "apple, banana, cherry"
```

`Join` also accepts `Utf8StringSequence[]`, `IEnumerable<Utf8StringMemory>`,
`IEnumerable<Utf8StringSequence>`, `object?[]` and `IEnumerable<object?>`.

## 7. Formatting

`Utf8String.Format` is an interpolated-string handler that writes UTF-8 directly — no intermediate
`string`, no `Encoding` call.

```csharp
Utf8StringMemory name = Utf8String.Convert("World");

Utf8StringMemory greeting = Utf8String.Format($"Hello, {name}!");
Utf8StringMemory left = Utf8String.Format($"|{name,-10}|");   // "|World     |"
Utf8StringMemory right = Utf8String.Format($"|{name,10}|");   // "|     World|"

// BCL formattable types work too
Utf8StringMemory mixed = Utf8String.Format($"n={42:X4}, d={1.5:F1}");   // "n=002A, d=1.5"
```

For hot paths, pass your own buffer and get a `Utf8StringSpan` back — zero heap allocation:

```csharp
Utf8StringMemory name = Utf8String.Convert("World");
Span<byte> buffer = stackalloc byte[64];
Utf8StringSpan result = Utf8String.Format(buffer, $"Hello, {name}!");
```

Alignment right-aligns when positive and left-aligns when negative. If the supplied buffer is too
small, an `InternalBufferOverflowException` is thrown.

### Supported value types

| Value | Overload selected | Allocation | Notes |
| --- | --- | --- | --- |
| Anything implementing `IUtf8SpanFormattable` — the three `Utf8String*` types, the BCL numerics, `char`, `DateTime`, `DateTimeOffset`, `Guid`, … | `AppendFormatted<T> where T : IUtf8SpanFormattable, allows ref struct` | none (pooled scratch only) | Fastest path; `Utf8String*` values additionally accept the prefix specifiers in [section 8](#8-format-specifiers) |
| `string` | `AppendFormatted(string?)` | none | `null` is skipped entirely |
| `ReadOnlySpan<char>`, `Span<char>` | `AppendFormatted(ReadOnlySpan<char>)` | none | Alignment counts UTF-16 code units, not bytes; the format string is ignored |
| `bool` | `AppendFormatted(bool)` | none | Always `True` / `False`; the format string is ignored |
| Enumerations, `int?` and other nullable value types, and any other reference type | `AppendFormatted(object?)` | **boxes the value** | Rendered with `IFormattable.ToString(format, null)` when available, otherwise `object.ToString()`; `null` is skipped |

```csharp
object boxed = 254;
bool flag = true;
ReadOnlySpan<char> text = "ready";
DayOfWeek day = DayOfWeek.Friday;
int? count = null;

Utf8StringMemory s = Utf8String.Format($"{boxed:X}|{flag}|{text}|{day}|{count}");
// "FE|True|ready|Friday|"
```

`null` is always skipped rather than rendered as an empty string, matching
`DefaultInterpolatedStringHandler`. `ReadOnlySpan<byte>` and `byte[]` **cannot** be interpolated —
there is no overload for them, and adding one would make `byte[]` ambiguous between the span form and
the `object?` form. Convert first (`Utf8String.Convert(bytes)`, or a `Utf8StringSpan`) or interpolate
the decoded `string`.

The `object?` path boxes and builds an intermediate `string`. Keep it out of hot loops and prefer a
type that implements `IUtf8SpanFormattable`.

## 8. Format specifiers

When the formatted value is a `Utf8String*` type, the format string may begin with a **prefix** that
parses the UTF-8 bytes as some other type and then re-formats it. Prefix matching is case-insensitive,
and everything after the prefix is handed to the parsed type's own `TryFormat`.

| Prefix | Parses as | Parse options |
| --- | --- | --- |
| `int:` | `Int128` | `Integer \| AllowThousands` |
| `uint:` | `UInt128` | `Integer \| AllowThousands` |
| `hex:` | `Int128` | `HexNumber` |
| `uhex:` | `UInt128` | `HexNumber` |
| `double:` | `double` | `Float \| AllowThousands` |
| `decimal:` | `decimal` | `Float \| AllowThousands` |
| `DateTime:` | `DateTime` | `AllowWhiteSpaces` |
| `DateTimeOffset:` | `DateTimeOffset` | `AllowWhiteSpaces` |
| `DateTimeL:` | `DateTime` | `AllowWhiteSpaces \| AssumeLocal` |
| `DateTimeOffsetL:` | `DateTimeOffset` | `AllowWhiteSpaces \| AssumeLocal` |
| `DateTimeU:` | `DateTime` | `AllowWhiteSpaces \| AssumeUniversal \| AdjustToUniversal` |
| `DateTimeOffsetU:` | `DateTimeOffset` | `AllowWhiteSpaces \| AssumeUniversal \| AdjustToUniversal` |

An empty format — or one that matches no prefix — copies the bytes through unchanged.

```csharp
Utf8StringMemory number = Utf8String.Convert("254");
Utf8StringMemory hex = Utf8String.Convert("BC");
Utf8StringMemory date = Utf8String.Convert("2026-12-08 14:30:00");
Utf8StringMemory offset = Utf8String.Convert("2026-12-08T05:25:00.0001+01:00");

Console.WriteLine(Utf8String.Format($"|{number,-5:int:X}|"));                   // "|FE   |"
Console.WriteLine(Utf8String.Format($"|{hex,5:hex:D4}|"));                      // "| 0188|"
Console.WriteLine(Utf8String.Format($"|{number,7:uint:D6}|"));                  // "| 000254|"
Console.WriteLine(Utf8String.Format($"|{hex:uhex:X8}|"));                       // "|000000BC|"
Console.WriteLine(Utf8String.Format($"|{date:DateTime:yyyy-MM-dd HH:mm:ss}|")); // "|2026-12-08 14:30:00|"
Console.WriteLine(Utf8String.Format($"|{date:DateTimeU:o}|"));                  // "|2026-12-08T14:30:00.0000000Z|"
Console.WriteLine(Utf8String.Format($"|{offset:DateTimeOffset:zzz}|"));         // "|+01:00|"
Console.WriteLine(Utf8String.Format($"|{offset:DateTimeOffsetU:HH:mm:ss}|"));   // "|04:25:00|"
```

Because the remainder is passed straight to the BCL, the usual culture rules apply — prefer explicit
custom formats such as `yyyy-MM-dd` over the `/` date separator if you need stable output.

## 9. Comparers and dictionary lookups

`Utf8StringComparer` is the abstract base class (mirroring `StringComparer`) for comparing and hashing
`Utf8StringMemory` and `Utf8StringSequence`.

| Member | Description |
| --- | --- |
| `Ordinal` | Binary comparison — fastest, culture-free |
| `OrdinalIgnoreCase` | Ordinal, case-insensitive |
| `InvariantCulture` / `InvariantCultureIgnoreCase` | Culture-independent |
| `CurrentCulture` / `CurrentCultureIgnoreCase` | Current culture |
| `Create(CompareInfo, CompareOptions)` | Custom rule |
| `Create(CompareInfo, bool ignoreCase)` | Custom rule |
| `FromComparison(StringComparison)` | Map a `StringComparison` to a comparer |

> **Do not share one comparer instance between collections.** Except for `Ordinal` (and comparers created with
> `StringComparison.Ordinal` / `CompareOptions.Ordinal`), every comparer above keeps an internal cache of the UTF-8
> bytes and sort keys it compared most recently. That cache lives inside the comparer instance, is mutable and is not
> thread-safe, so a single instance used by several collections — or several threads — thrashes the cache and can race.
> Create a fresh comparer per collection:

```csharp
// Don't: one cached comparer shared by two collections
Utf8StringComparer shared = Utf8StringComparer.OrdinalIgnoreCase;
Dictionary<Utf8StringMemory, int> a = new(shared);
Dictionary<Utf8StringMemory, int> b = new(shared);

// Do: a separate comparer instance per collection
Dictionary<Utf8StringMemory, int> c = new(Utf8StringComparer.OrdinalIgnoreCase);
Dictionary<Utf8StringMemory, int> d = new(Utf8StringComparer.OrdinalIgnoreCase);
```

`Ordinal` holds no cache at all and can be shared freely.

It implements `IEqualityComparer<Utf8StringMemory>`, `IEqualityComparer<Utf8StringSequence>`, the
matching `IComparer<…>` interfaces and — importantly — `IAlternateEqualityComparer<Utf8StringSpan, …>`.

That last one lets a `Dictionary<Utf8StringMemory, TValue>` be queried with a stack-allocated
`Utf8StringSpan`, so lookups allocate nothing:

```csharp
Dictionary<Utf8StringMemory, int> map = new(Utf8StringComparer.Ordinal);
map.Add(Utf8String.Convert("hello"), 1);
map.Add(Utf8String.Convert("world"), 2);

// One-time setup: an alternate lookup keyed by Utf8StringSpan
var lookup = map.GetAlternateLookup<Utf8StringSpan>();

Span<byte> buffer = stackalloc byte[5];
"hello"u8.CopyTo(buffer);

int value = lookup[new Utf8StringSpan(buffer)];   // 1 — no allocation
```

You can also compare directly, and `HashSet<T>` works the same way:

```csharp
bool same = Utf8StringComparer.OrdinalIgnoreCase.Equals(
    Utf8String.Convert("HELLO"),
    Utf8String.Convert("hello"));                 // True

int order = Utf8StringComparer.Ordinal.Compare(
    Utf8String.Convert("apple"),
    Utf8String.Convert("banana"));                // -1

HashSet<Utf8StringMemory> set = new(Utf8StringComparer.Ordinal);
set.Add(Utf8String.Convert("a"));
```

## 10. Builders

Two builders, for two very different jobs:

| | `Utf8StringBuilder` | `Utf8StringCloningBuilder` |
| --- | --- | --- |
| Kind | `struct` | `class`, `IDisposable` |
| Copies bytes? | **No** — links existing segments into a chain | **Yes** — copies into pooled buffers |
| Append | `Utf8StringMemory`, `Utf8StringSequence`, `string` | `byte`, `char`, `Rune`, `string`, `Utf8StringSpan`, `Utf8StringSequence` |
| Result | `AsStringSequence()`, `ToString()` | `ToStringSequence()`, `ToString()`, `CopyTo(Span<byte>)` |
| `Length` | `long` | `long` |
| Reuse | `Clear()` | `Clear()` |
| Cleanup | none needed | must be disposed; `ToStringSequence()` disposes it |

Use `Utf8StringBuilder` when you already own the byte buffers and just want to present them as one
string (a header plus a body, for example). Use `Utf8StringCloningBuilder` when you are *producing* new
bytes — it buffers into `ArrayPool<byte>`-rented arrays, so it is far cheaper than repeated
concatenation.

```csharp
// Zero-copy: chain existing segments
Utf8StringBuilder builder = new();
builder.Append(Utf8String.Convert("Hello, "));
builder.Append(Utf8String.Convert("World!"));

Utf8StringSequence chained = builder.AsStringSequence();
Console.WriteLine(chained.ToString());         // "Hello, World!"
Console.WriteLine(chained.IsSingleSegment);    // False
```

```csharp
// Copying: accumulate new bytes, then materialise once
Utf8StringSequence result;

using (Utf8StringCloningBuilder builder = new())
{
    builder.Append('H');
    builder.Append(Utf8String.Convert("ello").Span);
    builder.Append(Utf8String.Convert(" world").Sequence);

    result = builder.ToStringSequence();       // "Hello world"
}
```

> `ToStringSequence()` finalises and disposes the builder. Calling it again — or appending afterwards —
> throws `ObjectDisposedException`.

`ToString()` and `CopyTo(Span<byte>)` read the accumulated bytes **without** consuming the builder, and
`Clear()` returns the pooled buffers so the same instance can be filled again:

```csharp
using Utf8StringCloningBuilder builder = new();

builder.Append("Hello, ");      // string is encoded for you
builder.Append("World!");

Console.WriteLine(builder.Length);          // 13
Console.WriteLine(builder.ToString());      // "Hello, World!"  (repeatable)

Span<byte> buffer = stackalloc byte[(int)builder.Length];
int written = builder.CopyTo(buffer);       // 13, builder still usable

builder.Clear();
builder.Append("Again");                    // reuse without reallocating
```

## 11. Enumerating bytes, chars and runes

All three types enumerate raw bytes, and offer `EnumerateChars()` / `EnumerateRunes()` for decoded
traversal without building a `string`.

```csharp
Utf8StringMemory text = Utf8String.Convert("あA");

foreach (byte current in text)
{
    // 227, 129, 130, 65
}

foreach (char current in text.EnumerateChars())
{
    // 'あ', 'A'
}

foreach (Rune current in text.EnumerateRunes())
{
    // U+3042, U+0041
}
```

Both `EnumerateChars` and `EnumerateRunes` take an optional `bool replaceInvalidSequences = true`. Pass
`false` if you would rather detect invalid sequences than have them replaced with U+FFFD.

## 12. UTF-8 validation

```csharp
Utf8StringMemory good = Utf8String.Convert("valid");
Utf8StringMemory bad = new([0xC0, 0x80]);

good.IsUtf8Valid();           // True
bad.IsUtf8Valid();            // False
good.Sequence.IsUtf8Valid();  // True
bad.Span.IsUtf8Valid();       // False
```

## 13. Performance guidance

* **Prefer `Utf8StringSpan` inside a method.** It is a `ref struct`, so the wrapper itself never allocates.
* **Use `StringComparison.Ordinal`** unless you genuinely need culture-aware rules — `Ordinal` compares bytes.
* **Build `Utf8SearchValues` once.** It prepares vectorised search tables; constructing it per call
  defeats the purpose.
* **Wrap `Utf8StringCloningBuilder` in `using`.** It returns pooled arrays on dispose.
* **Keep dictionary keys as `Utf8StringMemory` and look up with `Utf8StringSpan`** — see
  [section 9](#9-comparers-and-dictionary-lookups).
* **Avoid `ToString()` in loops.** It decodes to UTF-16 and allocates; compare and slice on the UTF-8
  value instead.

## 14. Gotchas

Verified against the current build — these are the things that surprise people:

1. **`IndexOf` / `LastIndexOf` require a `StringComparison`** when the argument is another UTF-8 string
   value. `text.IndexOf("World"u8)` does **not** compile; write
   `text.IndexOf("World"u8, StringComparison.Ordinal)`. The `byte` / `char` / `Rune` overloads are
   ordinal and take no comparison argument. `StartsWith`, `EndsWith` and `Contains` *do* have overloads
   that take no comparison and are ordinal.
2. **`StartsWithAny` / `EndsWithAny` and their `…AnyIndex` forms take `ReadOnlySpan<Utf8StringMemory>`.**
   A collection expression of `u8` literals such as `[".csv"u8, ".tsv"u8]` will not convert — build an
   array of `Utf8StringMemory` instead. A `ReadOnlySpan<Utf8StringSpan>` overload cannot be added either:
   `Utf8StringSpan` is a `ref struct`, and a `ref struct` cannot be a type argument. `…AnyIndex` has no
   default comparison; pass one explicitly.
3. **`PadLeft` / `PadRight` count *bytes*, not runes**, and pad with a single `byte`. To pad to a
   character width, compare against `RuneCount` and pad with a multi-byte character yourself.
4. **`Split` / `SplitAny` yield the same type as their source**: `Utf8StringSpan` on `Utf8StringSpan`,
   `Utf8StringMemory` on `Utf8StringMemory` and `Utf8StringSequence` on `Utf8StringSequence` — never
   `string`. (`foreach (Utf8StringSequence f in memory.Split(…))` still compiles, because
   `Utf8StringMemory` converts implicitly to `Utf8StringSequence`.) The multi-character **separator**
   follows the opposite rule: `Split` takes a `Utf8StringSpan`, `SplitEnumerable` a `Utf8StringMemory`.
5. **All split enumerators are `ref struct`s**, on all three types, so `Split` / `SplitAny` cannot be used
   with LINQ at all — use `SplitEnumerable` / `SplitAnyEnumerable` on `Utf8StringMemory` or
   `Utf8StringSequence` when you need `Select`, `ToList` and friends. `Utf8StringSpan` has no LINQ option.
   A `Utf8StringMultiSpan` holding no separator throws `ArgumentOutOfRangeException`, and an empty
   `ReadOnlySpan<…>` separator set throws `ArgumentException`.
6. **`Replace` returns `Utf8StringSequence`**, even when the source is a `Utf8StringMemory`.
7. **`Slice(Range)` on `Utf8StringSequence` can only *name* `int` offsets.** The bounds are computed with
   `long` arithmetic, so sequences longer than 2 GiB slice correctly — but a `Range` endpoint is an `Int32`,
   so `start..` cannot address a position more than 2 GiB from the front (`^k` counts back from the end and
   is unaffected). Use `Slice(long start, long length)` when you need a `long` start offset.
8. **`RuneCount` counts an invalid or truncated sequence as one rune**, matching
   `EnumerateRunes(replaceInvalidSequences: true)`. It scans the whole value on every call — it is not
   cached.
9. **`Utf8StringSpan` is a `ref struct`.** It cannot be boxed, stored in a field, captured by an iterator
    or lambda, or used as a generic argument where the type parameter does not declare `allows ref struct`.
    In particular `Console.WriteLine($"{span}")` fails — use `span.ToString()`.
10. **`new Utf8SearchValues("abc")` is obsolete-as-error.** Use `new Utf8SearchValues('a', 'b', 'c')` or
    `new Utf8SearchValues(Utf8String.Convert("abc"))`.
11. **`AsciiToUpper` / `AsciiToLower` only affect ASCII.** Non-ASCII characters pass through unchanged.
12. **`Utf8StringSequence.Length` is `long`.**
13. **`ToStringSequence()` consumes a `Utf8StringCloningBuilder`.** Use `ToString()` or
    `CopyTo(Span<byte>)` when you need to read the value without losing the builder, and `Clear()` to
    start over.
14. **`builder.Append(null)` does not compile on `Utf8StringCloningBuilder`.** The `null` literal converts
    both to `string?` and — through `byte[]` — to `Utf8StringSpan`, so the call is ambiguous (CS0121).
    Write `Append((string?)null)`; like `StringBuilder`, that appends nothing.
15. **Comparers other than `Ordinal` cache state internally.** One comparer instance belongs to one collection; see
     [section 9](#9-comparers-and-dictionary-lookups).
16. **`byte[]` and `ReadOnlySpan<byte>` cannot be interpolated.** `Utf8String.Format($"…")` has no overload for
     raw UTF-8 spans, so convert first (`Utf8String.Convert(bytes)`, or a `Utf8StringSpan`) or interpolate the
     decoded `string`. Anything that falls through to the `object?` overload is boxed — see
     [Supported value types](#supported-value-types).

## 15. Repository layout

```text
Utf8String.slnx
├── global.json                        opts `dotnet test` in to the Microsoft Testing Platform runner
├── Utf8String/                        the library (net10.0, namespace YuuSaku.Text)
│   ├── Utf8String/                    Utf8String (Convert / Format / Join / TryFormat),
│   │                                  builders, Utf8StringComparer, Utf8SearchValues,
│   │                                  InterpolatedUtf8StringHandler, split enumerators
│   ├── Utf8StringSpan/                Utf8StringSpan core (ctor, compare, equals, format, enumerators)
│   ├── Utf8StringMemory/              Utf8StringMemory core
│   ├── Utf8StringSequence/            Utf8StringSequence core
│   ├── Utf8StringSpanExpansions/      one file per extension method on Utf8StringSpan
│   ├── Utf8StringMemoryExpansions/    one file per extension method on Utf8StringMemory
│   ├── Utf8StringSequenceExpansions/  one file per extension method on Utf8StringSequence
│   └── Utf8StringExpansions/          shared internal helpers (SequenceEqual, SequenceCompareTo, …)
└── Utf8String.Tests/                  xUnit v3 test suite, mirrors the source layout
```

## 16. Building and testing

A .NET 10 SDK is required.

```bash
dotnet build Utf8String.slnx
```

The test project is an [xUnit v3](https://xunit.net/) application that runs on the
[Microsoft Testing Platform](https://learn.microsoft.com/dotnet/core/testing/microsoft-testing-platform-intro)
runner rather than VSTest, so `dotnet test` has to be opted in. A `global.json` next to the solution
already does this:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

```bash
dotnet test Utf8String.slnx
```

Without that opt-in, `dotnet test` stops with *“Testing with VSTest target is no longer supported by
Microsoft.Testing.Platform on .NET 10 SDK and later.”* These two commands work without any
`global.json`:

```bash
# build and run the whole suite
dotnet run --project Utf8String.Tests/Utf8String.Tests.csproj

# run the already-built test application, e.g. a subset
Utf8String.Tests/bin/Debug/net10.0/Utf8String.Tests.exe --filter AsciiToUpper
```

## 17. License

MIT © 2026 Yuuya Sakurai. See [LICENSE](LICENSE).

---

# 日本語

## 目次

1. [なぜ使うのか](#1-なぜ使うのか)
2. [インストール](#2-インストール)
3. [クイックスタート](#3-クイックスタート)
4. [型の選び方](#4-型の選び方)
5. [値の作成と相互運用](#5-値の作成と相互運用)
6. [操作一覧](#6-操作一覧)
7. [フォーマット](#7-フォーマット)
8. [書式指定子](#8-書式指定子)
9. [比較子と辞書検索](#9-比較子と辞書検索)
10. [ビルダー](#10-ビルダー)
11. [バイト・char・Rune の列挙](#11-バイトcharrune-の列挙)
12. [UTF-8 検証](#12-utf-8-検証)
13. [パフォーマンスの指針](#13-パフォーマンスの指針)
14. [注意点](#14-注意点)
15. [リポジトリ構成](#15-リポジトリ構成)
16. [ビルドとテスト](#16-ビルドとテスト)
17. [ライセンス](#17-ライセンス)

---

## 1. なぜ使うのか

.NET の `string` は UTF-16 です。UTF-8 のバイト列を調べたいとき、通常は `string` へのデコード、
そして結果を再び UTF-8 に戻すエンコード、両方のコストを払うことになります。`Utf8String` はこの
両方を不要にします。

| `Utf8String` を使わない | `Utf8String` を使う |
| --- | --- |
| `Encoding.UTF8.GetString(bytes).StartsWith("GET ")` | `span.StartsWith("GET "u8, StringComparison.Ordinal)` |
| デコード → `Substring` → 再エンコード | `Slice(...)` — アロケーションなし |
| 辞書のキーは `string`、検索のたびに割り当て | `Utf8StringMemory` のキーをスタックの `Utf8StringSpan` で検索 |

すでに UTF-8 のバイト列を持っている、あるいは生成できる場面で使ってください。
`System.IO.Pipelines`、`Socket` による受信、`Stream.Read(Span<byte>)`、`Utf8JsonReader`、
メモリマップドファイル、プロトコルパーサ、ログ転送、そしてプロファイリングで
`Encoding.UTF8.GetString` が現れるようなループが対象です。

数十個の文字列を扱う程度の用途なら、シンプルな `string` のままで十分です。

## 2. インストール

```bash
dotnet add package YuuSaku.Text.Utf8String
```

| | |
| --- | --- |
| パッケージ | `YuuSaku.Text.Utf8String` |
| ターゲットフレームワーク | `net10.0` |
| 名前空間 | `YuuSaku.Text` |
| ライセンス | MIT |

```csharp
using YuuSaku.Text;
```

## 3. クイックスタート

```csharp
using YuuSaku.Text;

Utf8StringMemory hello = Utf8String.Convert("Hello, World!");

Console.WriteLine(hello.ToString());   // "Hello, World!"
Console.WriteLine(hello.Length);       // 13
Console.WriteLine(hello.IsEmpty);      // False

// string を作らずに検索
int index = hello.IndexOf((byte)'W');                              // 7
bool ok = hello.StartsWith("Hello"u8, StringComparison.Ordinal);   // True

// アロケーションなしで切り出し
Utf8StringMemory world = hello.Slice(7, 5);                        // "World"
```

## 4. 型の選び方

文字列値は 3 種類あります。選ぶ基準は「やりたい操作」ではなく **バイト列をどこに置くか** です。
操作内容は 3 種類で（ほぼ）共通です。

| 型 | ラップするもの | 宣言 | 使う場面 |
| --- | --- | --- | --- |
| `Utf8StringSpan` | `ReadOnlySpan<byte>` | `readonly ref struct` | スタック上の一時的な処理。ゼロ割り当てのパース、リクエストライン処理、ホットループ |
| `Utf8StringMemory` | `ReadOnlyMemory<byte>` | `readonly struct` | ヒープ上で保持するデータ。フィールド、コレクション、辞書のキー、`async` メソッド |
| `Utf8StringSequence` | `ReadOnlySequence<byte>` | `readonly struct` | 複数セグメントに分散したデータ。`PipeReader`、ビルダーの出力、非常に大きなバッファー |

補足:

* `Utf8StringSpan` は **`ref struct`** です。フィールドにできない、ボックス化できない、
  ラムダやイテレーターで捕捉できない、`await` をまたいで使えません。該当する場合は
  `Utf8StringMemory` を使ってください。
* `Utf8StringSequence.Length` は `long`、ほか 2 つは `int` です。
* `Utf8StringSequence` にはインデクサーも `AsSpan()` もありません。`FirstSpan`、`Slice`、
  `ToArray()` を使ってください。

型同士の変換は軽量で、明示的に行えます。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringSpan span = text.Span;             // コピーなしのビュー
Utf8StringSequence sequence = text.Sequence; // コピーなしのビュー

ReadOnlyMemory<byte> memory = text;          // 暗黙的変換
ReadOnlySpan<byte> raw = text.AsSpan();      // 暗黙的変換
byte[] array = text.ToArray();               // コピー発生
```

## 5. 値の作成と相互運用

3 種類とも、BCL 標準のバイトコンテナをコンストラクターと暗黙的変換で受け付けます。

| 変換元 | → `Utf8StringSpan` | → `Utf8StringMemory` | → `Utf8StringSequence` |
| --- | :---: | :---: | :---: |
| `ReadOnlySpan<byte>` | 暗黙的 | — | — |
| `Span<byte>` | 暗黙的 | — | — |
| `ReadOnlyMemory<byte>` | 暗黙的 | 暗黙的 | 暗黙的 |
| `Memory<byte>` | 暗黙的 | 暗黙的 | 暗黙的 |
| `byte[]` | 暗黙的 | 暗黙的 | 暗黙的 |
| `ReadOnlySequence<byte>` | — | — | 暗黙的 |
| `Utf8StringMemory` | 暗黙的 | — | 暗黙的 |
| `Utf8StringSpan` | — | `ToMemory()` 経由 | `new Utf8StringSequence(...)` 経由 |

```csharp
using System.Text;
using YuuSaku.Text;

Utf8StringMemory a = Utf8String.Convert("Hello");         // string から
Utf8StringMemory b = Encoding.UTF8.GetBytes("こんにちは"); // byte[] から
Utf8StringMemory c = "Hello"u8.ToArray();                 // UTF-8 リテラルから

Span<byte> buffer = stackalloc byte[64];
Utf8StringSpan stackString = new(buffer);                 // スタック上の作業領域
stackString = stackString.Slice(0, 5);
```

> `"literal"u8` は `ReadOnlySpan<byte>` を生成し、`Utf8StringSpan` へは変換できますが
> `Utf8StringMemory` へは変換できません。`Utf8StringMemory` が欲しい場合は
> `Utf8String.Convert("literal")` または `"literal"u8.ToArray()` を使ってください。

## 6. 操作一覧

下表に例外がある場合を除き、すべての操作が 3 種類に揃っています。

| 分類 | メソッド | `Span` | `Memory` | `Sequence` | 戻り値 |
| --- | --- | :---: | :---: | :---: | --- |
| 検索 | `IndexOf`, `LastIndexOf` | ✅ | ✅ | ✅ | `int` |
| いずれかを検索 | `IndexOfAny`, `LastIndexOfAny` | ✅ | ✅ | ✅ | `int` |
| 包含 | `Contains` | ✅ | ✅ | ✅ | `bool` |
| いずれかの接頭辞 | `StartsWithAny`, `StartsWithAnyIndex` | ✅ | ✅ | ✅ | `bool` / `int` |
| いずれかの接尾辞 | `EndsWithAny`, `EndsWithAnyIndex` | ✅ | ✅ | ✅ | `bool` / `int` |
| 接頭辞 / 接尾辞 | `StartsWith`, `EndsWith` | ✅ | ✅ | ✅ | `bool` |
| トリミング | `Trim`, `TrimStart`, `TrimEnd` | ✅ | ✅ | ✅ | 同一型 |
| 接頭辞 / 接尾辞除去 | `TrimPrefix`, `TrimSuffix` | ✅ | ✅ | ✅ | 同一型 |
| 分割（`foreach`） | `Split`, `SplitAny` | ✅ | ✅ | ✅ | `Utf8StringSpan` / `Utf8StringMemory` / `Utf8StringSequence` の `ref struct` 列挙子 |
| 分割（LINQ） | `SplitEnumerable`, `SplitAnyEnumerable` | ❌ | ✅ | ✅ | `IEnumerable<Utf8StringMemory>` / `IEnumerable<Utf8StringSequence>` |
| 埋め | `PadLeft`, `PadRight` | ✅ | ✅ | ✅ | 同一型 |
| 切り出し | `Slice(int, int)`, `Slice(Range)`, `this[Range]` | ✅ | ✅ | ✅ | 同一型 |
| 外へのコピー | `CopyTo`, `TryCopyTo` | ✅ | ✅ | ✅ | `void` / `bool` |
| 文字数 | `RuneCount` | ✅ | ✅ | ✅ | `int` |
| 置換 | `Replace` | ✅ | ✅ | ✅ | `Utf8StringSequence` |
| 大文字 / 小文字 | `AsciiToUpper`, `AsciiToLower` | ✅ | ✅ | ✅ | `Utf8StringMemory` |
| ヌル判定 | `IsNullOrEmpty`, `IsNullOrWhiteSpace` | ✅ | ✅ | ✅ | `bool` |
| 比較 | `CompareOrdinal`, `CompareTo`, `Equals` | ✅ | ✅ | ✅ | `int` / `bool` |
| フォーマット | `TryFormat(Span<byte>, …)`, `TryFormat(Span<char>, …)` | ✅ | ✅ | ✅ | `bool` |

### 検索

`IndexOf` / `LastIndexOf` は `byte`・`char`・`Rune` を順序比較で受け付けます。
別の UTF-8 文字列値を渡す場合は `StringComparison` が必須です。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

int byteIndex = text.IndexOf((byte)'W');   // 7
int charIndex = text.IndexOf(',');         // 5
int runeIndex = text.IndexOf('!');         // 12
int last = text.LastIndexOf((byte)'l');    // 10

int ordinal = text.IndexOf(Utf8String.Convert("World"), StringComparison.Ordinal);               // 7
int ignoreCase = text.IndexOf(Utf8String.Convert("WORLD"), StringComparison.OrdinalIgnoreCase);   // 7

bool contains = text.Contains(Utf8String.Convert("World"));   // True（順序比較）
```

`out int matchLength` を取るオーバーロードを使えば、マッチが消費したバイト数を取得できます。
カルチャ依存のマッチがパターンと異なる長さになるとき（大文字小文字の折り返しなど）に便利です。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

int index = text.IndexOf(Utf8String.Convert("WORLD"), out int matchLength, StringComparison.OrdinalIgnoreCase);
// index = 7, matchLength = 5
```

`IndexOfAny` / `LastIndexOfAny` は `Utf8SearchValues` を受け付けます。一度作って使い回してください。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8SearchValues separators = new(',', ';', ' ');
int position = text.IndexOfAny(separators);   // 5

Utf8SearchValues words = new(Utf8String.Convert("World"), Utf8String.Convert("C#"));
int word = text.IndexOfAny(words);            // 7
```

`Utf8StringMultiSpan` はスタック専用の代替手段です。`"…"u8` リテラルを最大 16 個そのまま渡せます。
保持するのは各値への参照だけでバイト列そのものは保持しないため、生成もコピーも発生しません。

```csharp
Utf8StringSpan request = "GET /index.html HTTP/1.1"u8;

Utf8StringMultiSpan targets = new("POST"u8, "HTTP/1.1"u8, "/index.html"u8);

int hit = request.IndexOfAny(targets);   // 4 → "/index.html"
```

`Utf8StringMemory` と `Utf8StringSequence` も同じ引数を受け付けます。返るのは最初に一致した値の
バイトオフセットです（`Utf8StringSequence` では `long`）。長さを 1 バイトで保存しているため、
いずれの値も 255 バイト以下である必要があります。

```csharp
Utf8StringMemory text = Utf8String.Convert("the quick brown fox");
Utf8StringSequence sequence = text;

Utf8StringMultiSpan animals = new("cat"u8, "fox"u8, "dog"u8);

int memoryHit = text.IndexOfAny(animals);         // 16
long sequenceHit = sequence.IndexOfAny(animals);  // 16
```

`Contains` も `IndexOf` と同じ形です。比較を指定しなければ順序比較になり、`StringComparison`、
または `CompareInfo` と `CompareOptions` の組み合わせを受け付けます。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

text.Contains("llo"u8);                                                  // True（順序比較）
text.Contains("world"u8, StringComparison.OrdinalIgnoreCase);             // True
text.Contains("WORLD"u8, StringComparison.Ordinal);                       // False
text.Contains("llo"u8, CultureInfo.InvariantCulture.CompareInfo, CompareOptions.None);   // True
```

### 接頭辞と接尾辞

```csharp
Utf8StringMemory request = Utf8String.Convert("GET /index.html HTTP/1.1");

bool isGet = request.StartsWith("GET "u8, StringComparison.Ordinal);   // True
bool isHttp = request.EndsWith("1.1"u8, StringComparison.Ordinal);     // True
bool firstByte = request.StartsWith((byte)'G');                        // True

// 複数の接頭辞のうちどれが一致したのか（配列の添字、不一致なら -1）
int matched = request.StartsWithAnyIndex(
    [Utf8String.Convert("GET "), Utf8String.Convert("POST ")],
    StringComparison.Ordinal);                                        // 0
```

`StartsWith` / `EndsWith` には `StringComparison` を取らない順序比較のオーバーロードもあるため、
よくあるケースはそのまま書けます。

```csharp
bool isGet = request.StartsWith("GET "u8);                        // True（順序比較）
bool isHttp = request.EndsWith("1.1"u8);                          // True（順序比較）
bool same = request.StartsWith(Utf8String.Convert("GET "));        // True（順序比較）
```

`StartsWithAny` / `EndsWithAny` は yes / no を返し、`…AnyIndex` 系は「どれが一致したか」を返します
（不一致なら `-1`）。`…AnyIndex` は比較を明示する必要があります。

```csharp
Utf8StringMemory[] methods = [Utf8String.Convert("GET "), Utf8String.Convert("POST ")];

bool isKnown = request.StartsWithAny(methods);                     // True
int which = request.StartsWithAnyIndex(methods, StringComparison.Ordinal);   // 0

Utf8StringMemory file = Utf8String.Convert("report.csv");
Utf8StringMemory[] extensions = [Utf8String.Convert(".csv"), Utf8String.Convert(".tsv")];

bool isData = file.EndsWithAny(extensions);                        // True
int kind = file.EndsWithAnyIndex(extensions, StringComparison.Ordinal);      // 0
```

### トリミング

`Trim*` のオーバーロードは、引なし（空白文字）、`char` / `Rune`、`Utf8StringMemory` の接辞、
`Utf8SearchValues` の集合、あるいは複数の値を同時に受け付けます。

```csharp
Utf8StringMemory padded = Utf8String.Convert("  Hello, World!  ");

Utf8StringMemory trimmed = padded.Trim();       // "Hello, World!"
Utf8StringMemory start = padded.TrimStart();    // "Hello, World!  "
Utf8StringMemory end = padded.TrimEnd();        // "  Hello, World!"

Utf8StringMemory quoted = Utf8String.Convert("\"Hello, World!\"");
Utf8StringMemory unquoted = quoted.Trim('"');   // "Hello, World!"

// TrimPrefix / TrimSuffix は文字集合ではなく文字列そのものを除去します
Utf8StringMemory path = Utf8String.Convert("/api/users");
Utf8StringMemory tail = path.TrimPrefix("/api"u8);     // "/users"
Utf8StringMemory head = path.TrimSuffix("/users"u8);   // "/api"
```

接辞が 1 つなら直接渡せます — `Utf8String.Convert` で包む必要も `.ToArray()` でコピーする必要もありません。
複数まとめて指定する場合従来どおり `params ReadOnlySpan<Utf8StringMemory>` です。

```csharp
Utf8StringMemory namespaced = Utf8String.Convert("System.Text.Json");
Utf8StringMemory bare = namespaced.TrimPrefix("System."u8);   // "Text.Json"
```

### 埋め

`PadLeft` / `PadRight` は `totalWidth` **バイト**になるまで 1 バイトの埋め文字（既定はスペース）で
伸ばします。すでに十分な幅がある場合、`Utf8StringSequence` はコピーせず元値をそのまま返します。
`Utf8StringSpan` と `Utf8StringMemory` は新しいバッファーを割り当てます。

```csharp
Utf8StringMemory cell = Utf8String.Convert("42");

Utf8StringMemory left = cell.PadLeft(6);              // "    42"
Utf8StringMemory right = cell.PadRight(6, (byte)'.'); // "42...."
```

### 切り出しと Range

3 型すべてが `Range` を受け付けます（末尾からの添字も可能）。切り出しはバイトをコピーしません。

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringMemory greeting = text[..5];        // "Hello"
Utf8StringMemory subject = text[7..];         // "World!"
Utf8StringMemory tail = text[^6..^1];         // "World"
Utf8StringMemory same = text.Slice(..);       // 全体の値
```

`Utf8StringSequence` も同じ構文を受け付けます。`int` に収まらないオフセットは
`Slice(long start, long length)` オーバーロードを使います。

```csharp
Utf8StringSequence seq = Encoding.UTF8.GetBytes("Hello, World!");

Utf8StringSequence part = seq[7..];            // "World!"
Utf8StringSequence byLong = seq.Slice(7L, 6L); // long のオフセット
```

### 文字数を数える

`Length` は常にバイト数です。`RuneCount` はアロケーションせずに文字数だけを数えます。

```csharp
Utf8StringMemory emoji = Utf8String.Convert("😀abc");

emoji.Length;      // 7 バイト
emoji.RuneCount;   // 4 文字
```

不正または途中で切れたシーケンスは 1 文字として数えます（`EnumerateRunes(replaceInvalidSequences: true)` と同じ挙動）。

### 分割

`Split` と `SplitAny` は配列ではなく **遅延列挙子** を返すため、分割の時点でアロケーションは発生しません。
ただし列挙子はすべて `ref struct` です。`foreach` では最速でアロケーションフリーですが
`IEnumerable<T>` を実装していないため、**LINQ は使えません**。LINQ が必要な場合は対になる
`SplitEnumerable` / `SplitAnyEnumerable` を使ってください。こちらは通常の `IEnumerable<T>` を返します。

| API | 戻り値 | 使える場所 |
| --- | --- | --- |
| `Split`, `SplitAny` | `ref struct` の列挙子 | `foreach` のみ |
| `SplitEnumerable`, `SplitAnyEnumerable` | `IEnumerable<Utf8StringMemory>` / `IEnumerable<Utf8StringSequence>` | `foreach` と LINQ の両方 |

要素の型は呼び出し元に追随します。`Utf8StringSpan` なら `Utf8StringSpan`、`Utf8StringMemory` なら
`Utf8StringMemory`、`Utf8StringSequence` なら `Utf8StringSequence` になるので、スタック上の解析は
スタックから出ません。

```csharp
Utf8StringMemory csv = Utf8String.Convert("apple,banana,cherry");

foreach (Utf8StringMemory field in csv.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
{
    Console.WriteLine(field.ToString());   // apple / banana / cherry
}

Utf8StringMemory mixed = Utf8String.Convert("apple,banana;cherry orange");
Utf8SearchValues separators = new(',', ';', ' ');

foreach (Utf8StringMemory field in mixed.SplitAny(separators))
{
    Console.WriteLine(field.ToString());   // apple / banana / cherry / orange
}
```

`SplitEnumerable` と `SplitAnyEnumerable` は、`foreach` 専用のものとまったく同じ区切りとオプションを
受け取ります。分割結果を LINQ に渡す場合はこちらを使ってください。

```csharp
Utf8StringMemory csv = Utf8String.Convert("apple,banana,cherry");

string[] upper = csv.SplitEnumerable((byte)',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(field => field.ToString().ToUpperInvariant())
                    .ToArray();                       // APPLE / BANANA / CHERRY

int count = csv.SplitEnumerable((byte)',').Count();   // 3
```

分割の切れ端は `Utf8StringMemory` / `Utf8StringSequence` の値として汎用 `IEnumerator<T>` 経由で
渡されるため、要素ごとのボックス化は発生せず、列挙可能にするために中間の配列や `List<T>` を
作る必要もありません。`Split` / `SplitAny` の `foreach` は引き続き完全にアロケーションフリーです。

| 呼び出し元 | `Split` の区切り | `SplitAny` の区切り | 要素の型 |
| --- | --- | --- | --- |
| `Utf8StringMemory` / `Utf8StringSequence` | `byte`・`char`・`Rune`・`Utf8StringSpan` | `ReadOnlySpan<byte>`・`ReadOnlySpan<char>`・`ReadOnlySpan<Rune>`・`Utf8StringMultiSpan`・`Utf8SearchValues` | `Utf8StringMemory`、`Utf8StringSequence` |
| `Utf8StringSpan` | `byte`・`char`・`Rune`・`Utf8StringSpan` | `ReadOnlySpan<byte>`・`ReadOnlySpan<char>`・`ReadOnlySpan<Rune>`・`Utf8StringMultiSpan`・`Utf8SearchValues` | `Utf8StringSpan` |

いずれも `StringSplitOptions`（`RemoveEmptyEntries` と `TrimEntries` の両方）を指定できます。

`SplitEnumerable` / `SplitAnyEnumerable` も同じ区切りを受け取りますが、複数文字の区切りだけは
`Utf8StringSpan` ではなく `Utf8StringMemory` です（LINQ 用のシーケンスはクラスで、クラスは
`ref struct` のフィールドを持てないため）。`Utf8StringMemory` から `Utf8StringSpan` への暗黙変換が
あるので `SplitEnumerable` で使える区切りは `Split` でも使えますが、逆は成り立ちません。
`SplitEnumerable` に `"…"u8` リテラルは渡せないため、`Utf8String.Convert("::")` や `byte[]` を
渡してください。

`Utf8StringSpan` 版の区切り集合がバイト形式なのは、`ReadOnlySpan<Utf8StringSpan>` が作れないためです
（`ref struct` は型引数に指定できません）。その代わりが `Utf8StringMultiSpan` で、最大 16 個の
`Utf8StringSpan` をインラインで保持する `ReadOnlySpan<Utf8StringMemory>` 相当の型です。

```csharp
Utf8StringSpan text = "apple,banana;cherry"u8;

foreach (Utf8StringSpan field in text.Split((byte)',', StringSplitOptions.RemoveEmptyEntries))
{
    Console.WriteLine(field.ToString());   // apple / banana;cherry
}

foreach (Utf8StringSpan field in text.SplitAny(new Utf8StringMultiSpan(","u8, ";"u8)))
{
    Console.WriteLine(field.ToString());   // apple / banana / cherry
}
```

区切りは 1 文字に限定されません。`"…"u8` リテラルなら、最大 16 個まで好きな組み合わせで渡せます。

```csharp
Utf8StringSpan row = "apple;banana::cherry||date"u8;

Utf8StringMultiSpan separators = new(";"u8, "::"u8, "||"u8);

foreach (Utf8StringSpan field in row.SplitAny(separators, StringSplitOptions.RemoveEmptyEntries))
{
    Console.WriteLine(field.ToString());   // apple / banana / cherry / date
}
```


`StringSplitOptions` はいつもどおり効きます。`TrimEntries` を使えば複数文字の区切りの前後にある
空白も取り除けます。

```csharp
Utf8StringSpan list = "red , green::blue"u8;

foreach (Utf8StringSpan field in list.SplitAny(new Utf8StringMultiSpan(" , "u8, "::"u8), StringSplitOptions.TrimEntries))
{
    Console.WriteLine(field.ToString());   // red / green / blue
}
```

マッチした区切りはまとめて消費されます。同じ位置で複数の値がマッチする場合は、集合で **先に並べた** 方が
優先されます。`"::"` と `":"` を同じ集合に入れるなら `"::"` を先に置いてください。

分割の列挙子はすべて `ref struct` なので、`Split` / `SplitAny` は 3 種類共通で `foreach` 専用です。
LINQ を使いたい場合は、バイトがスタックの外にある `Utf8StringMemory` と `Utf8StringSequence` でのみ
使える `SplitEnumerable` / `SplitAnyEnumerable` を使ってください。`Utf8StringSpan` 版が意図的に
存在しないのは、`Utf8StringSpan` が `ref struct` で型引数に指定できず、
`IEnumerable<Utf8StringSpan>` が作れないためです。スタック上の解析で `foreach` では足りない場合は、
必要な切れ端をその場で集めるか、`Utf8StringMemory` から始めてください。

`SplitAnyEnumerable` の `ReadOnlySpan<byte>` / `ReadOnlySpan<char>` / `ReadOnlySpan<Rune>`
オーバーロードは `scoped` です。遅延シーケンスが区切りのスパンを保持するため、区切りのバッファは
シーケンスと同じ期間生存させてください。区切りを再利用するなら `Utf8SearchValues` を使い、
`stackalloc` したスパンを `SplitAnyEnumerable` に渡してはいけません。

### 置換と大文字 / 小文字変換

```csharp
Utf8StringMemory text = Utf8String.Convert("Hello, World!");

Utf8StringSequence replaced = text.Replace(
    Utf8String.Convert("World").Span,
    Utf8String.Convert("C#").Span);
Console.WriteLine(replaced.ToString());    // "Hello, C#!"

Utf8StringMemory upper = text.AsciiToUpper();   // "HELLO, WORLD!"
Utf8StringMemory lower = text.AsciiToLower();   // "hello, world!"
```

`AsciiToUpper` / `AsciiToLower` は ASCII 範囲のみを扱います（高速でカルチャ非依存）。
常に新しい `Utf8StringMemory` を割り当てます。

### 連結

```csharp
Utf8StringMemory[] parts =
[
    Utf8String.Convert("apple"),
    Utf8String.Convert("banana"),
    Utf8String.Convert("cherry"),
];

Utf8StringSequence joined = Utf8String.Join(", "u8, parts);
Console.WriteLine(joined.ToString());      // "apple, banana, cherry"
```

`Join` は `Utf8StringSequence[]`、`IEnumerable<Utf8StringMemory>`、
`IEnumerable<Utf8StringSequence>`、`object?[]`、`IEnumerable<object?>` も受け付けます。

## 7. フォーマット

`Utf8String.Format` は補間文字列ハンドラーで、UTF-8 を直接書き出します。中間の `string` も
`Encoding` の呼び出しも発生しません。

```csharp
Utf8StringMemory name = Utf8String.Convert("World");

Utf8StringMemory greeting = Utf8String.Format($"Hello, {name}!");
Utf8StringMemory left = Utf8String.Format($"|{name,-10}|");   // "|World     |"
Utf8StringMemory right = Utf8String.Format($"|{name,10}|");   // "|     World|"

// BCL のフォーマット可能型も使えます
Utf8StringMemory mixed = Utf8String.Format($"n={42:X4}, d={1.5:F1}");   // "n=002A, d=1.5"
```

ホットパスでは自前のバッファーを渡して `Utf8StringSpan` を受け取れば、ヒープ割り当てはゼロです。

```csharp
Utf8StringMemory name = Utf8String.Convert("World");
Span<byte> buffer = stackalloc byte[64];
Utf8StringSpan result = Utf8String.Format(buffer, $"Hello, {name}!");
```

アライメントは正値で右寄せ、負値で左寄せになります。渡したバッファーが小さい場合は
`InternalBufferOverflowException` がスローされます。

### 補間できる値の型

| 値 | 選択されるオーバーロード | 割り当て | 備考 |
| --- | --- | --- | --- |
| `IUtf8SpanFormattable` を実装する型 — 3 種類の `Utf8String*` 型、BCL の数値型、`char`、`DateTime`、`DateTimeOffset`、`Guid` など | `AppendFormatted<T> where T : IUtf8SpanFormattable, allows ref struct` | なし（プールした作業バッファーのみ） | 最速の経路。`Utf8String*` 型ではさらに 8 章の接頭辞書式指定子が使えます |
| `string` | `AppendFormatted(string?)` | なし | `null` は完全にスキップされます |
| `ReadOnlySpan<char>`、`Span<char>` | `AppendFormatted(ReadOnlySpan<char>)` | なし | アライメントはバイト数ではなく UTF-16 コード単位で数えます。書式文字列は無視されます |
| `bool` | `AppendFormatted(bool)` | なし | 常に `True` / `False` です。書式文字列は無視されます |
| 列挙体、`int?` などの Null 許容値型、その他の参照型 | `AppendFormatted(object?)` | **値をボックス化します** | 利用可能なら `IFormattable.ToString(format, null)`、それ以外は `object.ToString()` を使用。`null` はスキップされます |

```csharp
object boxed = 254;
bool flag = true;
ReadOnlySpan<char> text = "ready";
DayOfWeek day = DayOfWeek.Friday;
int? count = null;

Utf8StringMemory s = Utf8String.Format($"{boxed:X}|{flag}|{text}|{day}|{count}");
// "FE|True|ready|Friday|"
```

`null` は空文字列として出力されるのではなく常にスキップされます。これは
`DefaultInterpolatedStringHandler` と同じ挙動です。`ReadOnlySpan<byte>` と `byte[]` は
**補間できません**。対応するオーバーロードが存在しないためで、追加すると `byte[]` が
スパン形式と `object?` 形式のどちらに束縛するか曖昧になります。先に
（`Utf8String.Convert(bytes)` や `Utf8StringSpan` へ）変換するか、デコードした `string` を
補間してください。

`object?` の経路はボックス化を行い、中間の `string` を生成します。ホットパスでは避け、
`IUtf8SpanFormattable` を実装する型を優先してください。

補間される値が `Utf8String*` 型のとき、書式文字列は **接頭辞** で始めることができます。
接頭辞は UTF-8 バイトを別の型として解析し、その型で再フォーマットします。接頭辞の照合は
大文字小文字を無視し、接頭辞より後ろは解析対象型の `TryFormat` にそのまま渡されます。

| 接頭辞 | 解析先の型 | 解析オプション |
| --- | --- | --- |
| `int:` | `Int128` | `Integer \| AllowThousands` |
| `uint:` | `UInt128` | `Integer \| AllowThousands` |
| `hex:` | `Int128` | `HexNumber` |
| `uhex:` | `UInt128` | `HexNumber` |
| `double:` | `double` | `Float \| AllowThousands` |
| `decimal:` | `decimal` | `Float \| AllowThousands` |
| `DateTime:` | `DateTime` | `AllowWhiteSpaces` |
| `DateTimeOffset:` | `DateTimeOffset` | `AllowWhiteSpaces` |
| `DateTimeL:` | `DateTime` | `AllowWhiteSpaces \| AssumeLocal` |
| `DateTimeOffsetL:` | `DateTimeOffset` | `AllowWhiteSpaces \| AssumeLocal` |
| `DateTimeU:` | `DateTime` | `AllowWhiteSpaces \| AssumeUniversal \| AdjustToUniversal` |
| `DateTimeOffsetU:` | `DateTimeOffset` | `AllowWhiteSpaces \| AssumeUniversal \| AdjustToUniversal` |

書式が空、またはどの接頭辞にも一致しない場合は、バイト列がそのままコピーされます。

```csharp
Utf8StringMemory number = Utf8String.Convert("254");
Utf8StringMemory hex = Utf8String.Convert("BC");
Utf8StringMemory date = Utf8String.Convert("2026-12-08 14:30:00");
Utf8StringMemory offset = Utf8String.Convert("2026-12-08T05:25:00.0001+01:00");

Console.WriteLine(Utf8String.Format($"|{number,-5:int:X}|"));                   // "|FE   |"
Console.WriteLine(Utf8String.Format($"|{hex,5:hex:D4}|"));                      // "| 0188|"
Console.WriteLine(Utf8String.Format($"|{number,7:uint:D6}|"));                  // "| 000254|"
Console.WriteLine(Utf8String.Format($"|{hex:uhex:X8}|"));                       // "|000000BC|"
Console.WriteLine(Utf8String.Format($"|{date:DateTime:yyyy-MM-dd HH:mm:ss}|")); // "|2026-12-08 14:30:00|"
Console.WriteLine(Utf8String.Format($"|{date:DateTimeU:o}|"));                  // "|2026-12-08T14:30:00.0000000Z|"
Console.WriteLine(Utf8String.Format($"|{offset:DateTimeOffset:zzz}|"));         // "|+01:00|"
Console.WriteLine(Utf8String.Format($"|{offset:DateTimeOffsetU:HH:mm:ss}|"));   // "|04:25:00|"
```

接頭辞より後ろは BCL にそのまま渡されるため、通常のカルチャ規則が適用されます。
出力を安定させたいなら、`/` の日付区切りではなく `yyyy-MM-dd` のような明示的なカスタム書式を
推奨します。

## 9. 比較子と辞書検索

`Utf8StringComparer` は `Utf8StringMemory` と `Utf8StringSequence` を比較・ハッシュするための
抽象基底クラスです（`StringComparer` に対応する位置づけです）。

| メンバー | 内容 |
| --- | --- |
| `Ordinal` | バイナリ比較 — 最速でカルチャ非依存 |
| `OrdinalIgnoreCase` | 順序比較、大文字小文字を無視 |
| `InvariantCulture` / `InvariantCultureIgnoreCase` | カルチャに依存しない |
| `CurrentCulture` / `CurrentCultureIgnoreCase` | 現在のカルチャ |
| `Create(CompareInfo, CompareOptions)` | カスタムルール |
| `Create(CompareInfo, bool ignoreCase)` | カスタムルール |
| `FromComparison(StringComparison)` | `StringComparison` を比較子へ変換 |

> **比較子のインスタンスを複数のコレクションで共有しないでください。** `Ordinal`（および `StringComparison.Ordinal` /
> `CompareOptions.Ordinal` で作成する比較子）を除き、上記の比較子はいずれも直近に比較した UTF-8 バイト列とソートキーを
> 内部キャッシュとして保持します。キャッシュは比較子のインスタンス内にあり、可変でスレッドセーフでもないため、一つの
> インスタンスを複数のコレクション（または複数のスレッド）で共有するとキャッシュが無駄に書き換えられ、競合するおそれが
> あります。コレクションごとに新しい比較子を作成してください。

```csharp
// 良くない例：キャッシュ付き比較子を 2 つのコレクションで共有
Utf8StringComparer shared = Utf8StringComparer.OrdinalIgnoreCase;
Dictionary<Utf8StringMemory, int> a = new(shared);
Dictionary<Utf8StringMemory, int> b = new(shared);

// 良い例：コレクションごとに別の比較子インスタンスを作成
Dictionary<Utf8StringMemory, int> c = new(Utf8StringComparer.OrdinalIgnoreCase);
Dictionary<Utf8StringMemory, int> d = new(Utf8StringComparer.OrdinalIgnoreCase);
```

`Ordinal` はキャッシュを持たないため、自由に共有できます。

`IEqualityComparer<Utf8StringMemory>`、`IEqualityComparer<Utf8StringSequence>`、対応する
`IComparer<…>`、そして重要なのは `IAlternateEqualityComparer<Utf8StringSpan, …>` の実装です。

後者のおかげで `Dictionary<Utf8StringMemory, TValue>` をスタック上の `Utf8StringSpan` で
検索でき、検索時のアロケーションはゼロになります。

```csharp
Dictionary<Utf8StringMemory, int> map = new(Utf8StringComparer.Ordinal);
map.Add(Utf8String.Convert("hello"), 1);
map.Add(Utf8String.Convert("world"), 2);

// 一度だけ設定：Utf8StringSpan をキーにした代替ルックアップ
var lookup = map.GetAlternateLookup<Utf8StringSpan>();

Span<byte> buffer = stackalloc byte[5];
"hello"u8.CopyTo(buffer);

int value = lookup[new Utf8StringSpan(buffer)];   // 1 — アロケーションなし
```

直接比較もできますし、`HashSet<T>` でも同じように使えます。

```csharp
bool same = Utf8StringComparer.OrdinalIgnoreCase.Equals(
    Utf8String.Convert("HELLO"),
    Utf8String.Convert("hello"));                 // True

int order = Utf8StringComparer.Ordinal.Compare(
    Utf8String.Convert("apple"),
    Utf8String.Convert("banana"));                // -1

HashSet<Utf8StringMemory> set = new(Utf8StringComparer.Ordinal);
set.Add(Utf8String.Convert("a"));
```

## 10. ビルダー

役割がまったく異なる 2 つのビルダーがあります。

| | `Utf8StringBuilder` | `Utf8StringCloningBuilder` |
| --- | --- | --- |
| 種別 | `struct` | `class`、`IDisposable` |
| バイトをコピーする？ | **しない** — 既存セグメントを連結して鎖にする | **する** — プールしたバッファーへコピー |
| Append | `Utf8StringMemory`、`Utf8StringSequence`、`string` | `byte`、`char`、`Rune`、`string`、`Utf8StringSpan`、`Utf8StringSequence` |
| 結果の取得 | `AsStringSequence()`、`ToString()` | `ToStringSequence()`、`ToString()`、`CopyTo(Span<byte>)` |
| `Length` | `long` | `long` |
| 再利用 | `Clear()` | `Clear()` |
| 後始末 | 不要 | 破棄が必要。`ToStringSequence()` で破棄される |

バイト列をすでに所有していて、それを 1 つの文字列として見せたいだけ（ヘッダーと本文など）なら
`Utf8StringBuilder` です。新しいバイト列を *生成している* のであれば
`Utf8StringCloningBuilder` を使ってください。`ArrayPool<byte>` から借りた配列に蓄積するため、
連結の繰り返しよりはるかに安くなります。

```csharp
// ゼロコピー：既存のセグメントを鎖でつなぐ
Utf8StringBuilder builder = new();
builder.Append(Utf8String.Convert("Hello, "));
builder.Append(Utf8String.Convert("World!"));

Utf8StringSequence chained = builder.AsStringSequence();
Console.WriteLine(chained.ToString());         // "Hello, World!"
Console.WriteLine(chained.IsSingleSegment);    // False
```

```csharp
// コピー：新しいバイトを蓄積し、最後に一度だけ実体化する
Utf8StringSequence result;

using (Utf8StringCloningBuilder builder = new())
{
    builder.Append('H');
    builder.Append(Utf8String.Convert("ello").Span);
    builder.Append(Utf8String.Convert(" world").Sequence);

    result = builder.ToStringSequence();       // "Hello world"
}
```

> `ToStringSequence()` はビルダーを確定させて破棄します。再度呼び出したり、その後に Append すると
> `ObjectDisposedException` がスローされます。

`ToString()` と `CopyTo(Span<byte>)` はビルダーを**消費せずに**蓄積済みのバイトを読み出せます。
`Clear()` はプールへバッファーを返して状態をリセットするため、同じインスタンスをもう一度使えます。

```csharp
using Utf8StringCloningBuilder builder = new();

builder.Append("Hello, ");      // string はその場でエンコードされます
builder.Append("World!");

Console.WriteLine(builder.Length);          // 13
Console.WriteLine(builder.ToString());      // "Hello, World!"（何度でも）

Span<byte> buffer = stackalloc byte[(int)builder.Length];
int written = builder.CopyTo(buffer);       // 13。ビルダーは引き続き使えます

builder.Clear();
builder.Append("Again");                    // 再確保せずに再利用
```

## 11. バイト・char・Rune の列挙

3 種類とも生のバイトを列挙でき、加えて `EnumerateChars()` / `EnumerateRunes()` により
`string` を作らずにデコードされた走査ができます。

```csharp
Utf8StringMemory text = Utf8String.Convert("あA");

foreach (byte current in text)
{
    // 227, 129, 130, 65
}

foreach (char current in text.EnumerateChars())
{
    // 'あ', 'A'
}

foreach (Rune current in text.EnumerateRunes())
{
    // U+3042, U+0041
}
```

`EnumerateChars` と `EnumerateRunes` はいずれも省略可能な
`bool replaceInvalidSequences = true` を取ります。無効なシーケンスを U+FFFD に置換するのではなく
検出したい場合は `false` を渡してください。

## 12. UTF-8 検証

```csharp
Utf8StringMemory good = Utf8String.Convert("valid");
Utf8StringMemory bad = new([0xC0, 0x80]);

good.IsUtf8Valid();           // True
bad.IsUtf8Valid();            // False
good.Sequence.IsUtf8Valid();  // True
bad.Span.IsUtf8Valid();       // False
```

## 13. パフォーマンスの指針

* **メソッドの中では `Utf8StringSpan` を優先してください。** `ref struct` なので、
  ラッパー自体はアロケーションしません。
* **`StringComparison.Ordinal` を使ってください。** カルチャ依存の規則が本当に必要でない限り、
  `Ordinal` はバイト列を比較するだけなので最速です。
* **`Utf8SearchValues` は一度だけ構築してください。** ベクトル化された検索テーブルを準備するため、
  呼び出しごとに構築すると意味がありません。
* **`Utf8StringCloningBuilder` は `using` で囲ってください。** 破棄時にプールへ配列を戻します。
* **辞書のキーは `Utf8StringMemory` にし、検索は `Utf8StringSpan` で行ってください。**
  詳しくは [9 章](#9-比較子と辞書検索) を参照してください。
* **ループ内で `ToString()` を呼ぶのは避けてください。** UTF-16 へデコードして割り当てます。
  UTF-8 の値のまま比較・切り出しをしてください。

## 14. 注意点

現在のビルドで実際に確認済みの、つまずきやすい点です。

1. **`IndexOf` / `LastIndexOf` は `StringComparison` が必須**です。引数が別の UTF-8 文字列値の場合に
   限ります。`text.IndexOf("World"u8)` は **コンパイルされません**。
   `text.IndexOf("World"u8, StringComparison.Ordinal)` と書いてください。
   `byte` / `char` / `Rune` のオーバーロードは順序比較で、比較引数を取りません。
   `StartsWith`、`EndsWith`、`Contains` には比較を取らず順序比較になるオーバーロードが**あります**。
2. **`StartsWithAny` / `EndsWithAny` と `…AnyIndex` 系が受け取るのは `ReadOnlySpan<Utf8StringMemory>`**
   です。`[".csv"u8, ".tsv"u8]` のような `u8` リテラルのコレクション式は変換できないため、
   `Utf8StringMemory` の配列を作ってください。`ReadOnlySpan<Utf8StringSpan>` のオーバーロードは
   追加できません（`Utf8StringSpan` は `ref struct` で、型引数に指定できないため）。
   `…AnyIndex` に比較の既定値はないので明示的に渡します。
3. **`PadLeft` / `PadRight` が数えるのは文字数ではなく *バイト数** です。埋めも 1 バイトです。
   文字幅に揃えたい場合は `RuneCount` と比較し、マルチバイト文字での埋めは自身で実装してください。
4. **`Split` / `SplitAny` の要素は呼び出し元と同じ型** です。`Utf8StringSpan` なら `Utf8StringSpan`、
   `Utf8StringMemory` なら `Utf8StringMemory`、`Utf8StringSequence` なら `Utf8StringSequence`
   （`string` ではありません）。`foreach (Utf8StringSequence f in memory.Split(…))` が今も
   コンパイルされるのは、`Utf8StringMemory` から `Utf8StringSequence` への暗黙変換があるからです。
   逆に複数文字の **区切り** は型が異なり、`Split` は `Utf8StringSpan`、`SplitEnumerable` は
   `Utf8StringMemory` を受け取ります。
5. **分割の列挙子はすべて `ref struct`** なので、3 種類共通で `Split` / `SplitAny` は LINQ を
   一切使えません。`Select` や `ToList` が必要なら `Utf8StringMemory` / `Utf8StringSequence` の
   `SplitEnumerable` / `SplitAnyEnumerable` を使ってください。`Utf8StringSpan` に LINQ の選択肢は
   ありません。区切りを 1 つも保持しない `Utf8StringMultiSpan` では `ArgumentOutOfRangeException`、
   空の `ReadOnlySpan<…>` の区切り集合では `ArgumentException` がスローされます。
6. **`Replace` の戻り値は `Utf8StringSequence`** です。元が `Utf8StringMemory` でもそうです。
7. **`Utf8StringSequence` の `Slice(Range)` が *指定できる* オフセットは `int` まで**です。境界の計算自体は
   `long` の演算で行うので 2 GiB を超えるシーケンスでも正しくスライスできますが、`Range` の端点は `Int32` のため
   `start..` で先頭から 2 GiB を超えた位置は指定できません（`^k` は末尾からの指定なので影響を受けません）。
   `long` の開始オフセットが必要なら `Slice(long start, long length)` を使ってください。
8. **`RuneCount` は不正または途中で切れたシーケンスを 1 文字として数えます**
   （`EnumerateRunes(replaceInvalidSequences: true)` と同じ）。毎回全体を走査し、キャッシュはしません。
9. **`Utf8StringSpan` は `ref struct` です。** ボックス化、フィールドへの格納、イテレーターや
   ラムダによる捕捉、`allows ref struct` を宣言していない型パラメーターへの指定はできません。
   特に `Console.WriteLine($"{span}")` は失敗するので `span.ToString()` を使ってください。
10. **`new Utf8SearchValues("abc")` はエラー扱いの obsolete です。**
    `new Utf8SearchValues('a', 'b', 'c')` または `new Utf8SearchValues(Utf8String.Convert("abc"))` を
    使ってください。
11. **`AsciiToUpper` / `AsciiToLower` が扱うのは ASCII だけ**です。ASCII 以外の文字はそのまま通過します。
12. **`Utf8StringSequence.Length` は `long` です。**
13. **`ToStringSequence()` は `Utf8StringCloningBuilder` を消費します。** ビルダーを残したまま読みたい場合は
    `ToString()` または `CopyTo(Span<byte>)` を、最初からやり直したい場合は `Clear()` を使ってください。
14. **`builder.Append(null)` は `Utf8StringCloningBuilder` ではコンパイルできません。** `null` リテラルが
    `string?` と（`byte[]` 経由の）`Utf8StringSpan` の両方に変換できるため、呼び出しが曖昧になります（CS0121）。
        `Append((string?)null)` と書いてください。`StringBuilder` と同じく何も追加されません。
    15. **`Ordinal` 以外の比較子は内部に状態をキャッシュします。** 一つの比較子インスタンスは一つのコレクション専用に使って
         ください（[9 章](#9-比較子と辞書検索)参照）。
    16. **`byte[]` と `ReadOnlySpan<byte>` は補間できません。** `Utf8String.Format($"…")` に生の UTF-8 スパン用の
         オーバーロードが無いため、先に（`Utf8String.Convert(bytes)` や `Utf8StringSpan` へ）変換するか、デコードした
         `string` を補間してください。`object?` のオーバーロードに落ちる値はボックス化されます
         （[補間できる値の型](#補間できる値の型)参照）。

## 15. リポジトリ構成

```text
Utf8String.slnx
├── global.json                        `dotnet test` を Microsoft Testing Platform ランナーに切り替える設定
├── Utf8String/                        ライブラリ本体（net10.0、名前空間 YuuSaku.Text）
│   ├── Utf8String/                    Utf8String（Convert / Format / Join / TryFormat）、
│   │                                  各種ビルダー、Utf8StringComparer、Utf8SearchValues、
│   │                                  InterpolatedUtf8StringHandler、分割列挙子
│   ├── Utf8StringSpan/                Utf8StringSpan の本体（コンストラクター、比較、等値、書式化、列挙）
│   ├── Utf8StringMemory/              Utf8StringMemory の本体
│   ├── Utf8StringSequence/            Utf8StringSequence の本体
│   ├── Utf8StringSpanExpansions/      Utf8StringSpan の拡張メソッドを 1 メソッド 1 ファイルで
│   ├── Utf8StringMemoryExpansions/    Utf8StringMemory の拡張メソッドを 1 メソッド 1 ファイルで
│   ├── Utf8StringSequenceExpansions/  Utf8StringSequence の拡張メソッドを 1 メソッド 1 ファイルで
│   └── Utf8StringExpansions/          共有の内部ヘルパー（SequenceEqual、SequenceCompareTo など）
└── Utf8String.Tests/                  xUnit v3 によるテスト。ソース構成をミラーしています
```

## 16. ビルドとテスト

.NET 10 SDK が必要です。

```bash
dotnet build Utf8String.slnx
```

テストプロジェクトは VSTest ではなく
[Microsoft Testing Platform](https://learn.microsoft.com/dotnet/core/testing/microsoft-testing-platform-intro)
ランナーで動作する [xUnit v3](https://xunit.net/) アプリケーションです。そのため `dotnet test` は
オプトインが必要で、ソリューションと同じ場所に `global.json` が同梱されています。

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

```bash
dotnet test Utf8String.slnx
```

このオプトインがないと、`dotnet test` は *“Testing with VSTest target is no longer supported by
Microsoft.Testing.Platform on .NET 10 SDK and later.”* で停止します。`global.json` を使わずに
実行する方法は次の 2 つです。

```bash
# ビルドしてから全テストを実行
dotnet run --project Utf8String.Tests/Utf8String.Tests.csproj

# 既存のビルド済みテストアプリを実行（絞り込み例）
Utf8String.Tests/bin/Debug/net10.0/Utf8String.Tests.exe --filter AsciiToUpper
```

## 17. ライセンス

MIT © 2026 Yuuya Sakurai. 詳細は [LICENSE](LICENSE) を参照してください。



