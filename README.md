# Utf8String Library / Utf8String ライブラリ

## English

### Overview
**Utf8String** is a high-performance .NET library (targeting .NET 10.0) that provides efficient UTF-8 string handling through a comprehensive set of immutable and mutable types. The library is designed for scenarios where UTF-8 encoding efficiency and memory performance are critical.

### Core Features

#### Primary Types
- **`Utf8StringSpan`**: Immutable ref struct wrapping `ReadOnlySpan<byte>` for stack-allocated UTF-8 data
- **`Utf8StringMemory`**: Immutable struct wrapping `ReadOnlyMemory<byte>` for heap-allocated UTF-8 data
- **`Utf8StringSequence`**: Immutable struct wrapping `ReadOnlySequence<byte>` for multi-segment UTF-8 sequences
- **`Utf8StringBuilder`**: Mutable builder for constructing UTF-8 sequences from multiple memory segments
- **`Utf8StringCloningBuilder`**: Efficient builder for constructing UTF-8 strings by cloning and accumulating byte data with automatic memory management

#### Key Capabilities
- **String Conversion**: Convert regular strings to UTF-8 encoded representations
- **Interpolated Strings**: Support for C# interpolated strings via `InterpolatedUtf8StringHandler`
- **String Operations**: Comprehensive operations including:
  - Search: `IndexOf`, `LastIndexOf`, `IndexOfAny`, `LastIndexOfAny`
  - Comparison: `CompareTo`, `SequenceEqual`, `StartsWith`, `EndsWith`
  - Manipulation: `Trim`, `TrimStart`, `TrimEnd`, `TrimPrefix`, `TrimSuffix`, `Replace`
  - Utility: `Contains`, `IsNullOrEmpty`, `IsNullOrWhiteSpace`, `Split`, `SplitAny`, `Join`
  - Case Conversion: `AsciiToUpper`, `AsciiToLower`

#### Performance Optimizations
- Stack-allocated spans for zero-allocation scenarios
- Efficient memory segment chaining for large sequences

---

## 日本語

### 概要
**Utf8String** は、効率的な UTF-8 文字列処理を提供する高性能な .NET ライブラリ（.NET 10.0 ターゲット）です。このライブラリは、UTF-8 エンコードの効率性とメモリパフォーマンスが重要なシナリオ向けに設計されています。

### コア機能

#### メインタイプ
- **`Utf8StringSpan`**: `ReadOnlySpan<byte>` をラップする不変リファレンス構造体（スタック割り当て UTF-8 データ用）
- **`Utf8StringMemory`**: `ReadOnlyMemory<byte>` をラップする不変構造体（ヒープ割り当て UTF-8 データ用）
- **`Utf8StringSequence`**: `ReadOnlySequence<byte>` をラップする不変構造体（マルチセグメント UTF-8 シーケンス用）
- **`Utf8StringBuilder`**: 複数のメモリセグメントから UTF-8 シーケンスを構築するためのミュータブルビルダー
- **`Utf8StringCloningBuilder`**: バイトデータをクローンして蓄積することで効率的に UTF-8 文字列を構築するビルダー（自動メモリ管理付き）

#### 主要機能
- **文字列変換**: 通常の文字列を UTF-8 エンコードされた表現に変換
- **補間文字列**: `InterpolatedUtf8StringHandler` を通じた C# 補間文字列のサポート
- **文字列操作**: 包括的な操作機能：
  - 検索：`IndexOf`, `LastIndexOf`, `IndexOfAny`, `LastIndexOfAny`
  - 比較：`CompareTo`, `SequenceEqual`, `StartsWith`, `EndsWith`
  - 操作：`Trim`, `TrimStart`, `TrimEnd`, `TrimPrefix`, `TrimSuffix`, `Replace`
  - ユーティリティ：`Contains`, `IsNullOrEmpty`, `IsNullOrWhiteSpace`, `Split`, `SplitAny`, `Join`
  - 大文字小文字変換：`AsciiToUpper`, `AsciiToLower`

#### パフォーマンス最適化
- ゼロ割り当てシナリオのためのスタック割り当て `Span`
- 大規模シーケンス向けの効率的なメモリセグメント連鎖

---

## Usage Examples / 使用例

### Basic Usage / 基本的な使い方

#### Creating UTF-8 Strings / UTF-8 文字列の作成

```csharp
using YuuSaku.Text;

// Convert from string
Utf8StringMemory memory =  Utf8String.Convert("Hello, World!");

// Create from byte array
byte[] utf8Bytes = Encoding.UTF8.GetBytes("日本語");
Utf8StringMemory japanese = new Utf8StringMemory(utf8Bytes);
```

#### Interpolated Strings / 補間文字列

```csharp
// Basic interpolated strings
Utf8StringMemory formatted = Utf8String.Format($"Hello, {name}!");

// With format specifiers (parsing + formatting)
// Parse integers with thousands separator, format as hex
var value = Utf8String.Format($" |{number,-5:int:X}| ");

// Parse hex numbers
var hexValue = Utf8String.Format($" |{hexData,5:hex:X}| ");

// Parse and format DateTime/DateTimeOffset with custom formats
var dateStr = Utf8String.Format($" |{dateTime:DateTime:yyyy-MM-dd HH:mm:ss}| ");
var offsetStr = Utf8String.Format($" |{offset:DateTimeOffset:ddd, MMM d, yyyy h:mm tt}| ");
```

#### Format Specifiers / 書式指定子

`Utf8String.Format()` provides the ability to parse a string, convert it, and then apply formatting. The following prefixes can be used to parse different types with different styles:

**Number Formats**:
- `int:` - Parse as `Int128` (`NumberStyles.Integer | NumberStyles.AllowThousands`)
- `uint:` - Parse as `UInt128` (`NumberStyles.Integer | NumberStyles.AllowThousands`)
- `hex:` - Parse as `Int128` in hexadecimal (`NumberStyles.HexNumber`)
- `uhex:` - Parse as `UInt128` in hexadecimal (`NumberStyles.HexNumber`)

**Floating-Point Formats**:
- `double:` - Parse as `double` (`NumberStyles.Float | NumberStyles.AllowThousands`)
- `decimal:` - Parse as `decimal` (`NumberStyles.Float | NumberStyles.AllowThousands`)

**Date/Time Formats**:
- `DateTime:` - Parse as `DateTime` (`DateTimeStyles.AllowWhiteSpaces`)
- `DateTimeOffset:` - Parse as `DateTimeOffset` (`DateTimeStyles.AllowWhiteSpaces`)
- `DateTimeL:` - Parse as `DateTime` assuming local time (`DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal`)
- `DateTimeOffsetL:` - Parse as `DateTimeOffset` assuming local time (`DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal`)
- `DateTimeU:` - Parse as `DateTime` assuming UTC (`DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal`)
- `DateTimeOffsetU:` - Parse as `DateTimeOffset` assuming UTC (`DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal`)

**Examples**:

```csharp
// Number parsing and formatting
var value0 = new Utf8StringSequence(" 254 "u8.ToArray());
var result = Utf8String.Format($" |{value0,-5:int:X}| ");  // " |FE   |" (decimal 254 as hex)

var value1 = new Utf8StringMemory("   BC "u8.ToArray());
result = Utf8String.Format($" |{value1,5:hex:D4}| ");  // " | 0188|" (hex BC as decimal)

// Date/time parsing and formatting
var dateValue = new Utf8StringSpan(" 2026-12-08 14:30:00 "u8);
result = Utf8String.Format($" |{dateValue:DateTime:yyyy-MM-dd HH:mm:ss}| ");
// " |2026-12-08 14:30:00|"

var offsetValue = new Utf8StringSpan(" 2026-12-08T05:25:00.0001+01:00 "u8);
result = Utf8String.Format($" |{offsetValue:DateTimeOffset:ddd, MMM d, yyyy h:mm tt (zzz)}| ");
// " |Tue, Dec 8, 2026 5:25 AM (+01:00)|"

// Local/UTC conversion
result = Utf8String.Format($" |{dateValue:DateTimeL:r}| ");  // RFC1123 format (local)
result = Utf8String.Format($" |{dateValue:DateTimeU:o}| ");  // ISO 8601 format (UTC)
```

#### Stack-Allocated UTF-8 / スタック割り当て UTF-8

```csharp
// Create span from memory
Utf8StringSpan span = memory.AsSpan();

// Direct span creation
Span<byte> buffer = stackalloc byte[100];
Utf8StringSpan span = new Utf8StringSpan(buffer);
```

#### Multi-Segment Sequences / マルチセグメントシーケンス

```csharp
// Create from multiple segments
var sequence = new Utf8StringSequence(
    new ReadOnlySequence<byte>(segment1),
    new ReadOnlySequence<byte>(segment2)
);

// Using builder
var builder = new Utf8StringBuilder();
builder.Append(memory1);
builder.Append(memory2);
Utf8StringSequence result = builder.AsStringSequence();
```

### Performance-Critical Scenarios / パフォーマンスクリティカルなシナリオ

#### Zero-Allocation with Spans / ゼロ割り当てスパン

```csharp
void ProcessUtf8Data(Span<byte> buffer)
{
    // No heap allocation - all on stack
    Utf8StringSpan span = new Utf8StringSpan(buffer);

    if (span.StartsWith("GET"u8))
    {
        // Process HTTP GET request
    }
}
```

#### Large File Processing / 大規模ファイル処理

```csharp
// Process large files in segments
var builder = new Utf8StringBuilder();

using (var stream = File.OpenRead("largefile.txt"))
{
    var buffer = ArrayPool<byte>.Shared.Rent(8192);
    try
    {
        int bytesRead;
        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            builder.Append(new Utf8StringMemory((buffer[..bytesRead]).ToArray()));
        }
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(buffer);
    }
}

Utf8StringSequence completeFile = builder.AsStringSequence();
```

### Common Patterns / 一般的なパターン

#### HTTP Request Processing / HTTP リクエスト処理

```csharp
public bool IsHttpGetRequest(ReadOnlySpan<byte> requestLine)
{
    Utf8StringSpan span = new Utf8StringSpan(requestLine);
    return span.StartsWith("GET "u8);
}
```

#### JSON Parsing Helper / JSON パースヘルパー

```csharp
public bool TryParseJson(ReadOnlySequence<byte> buffer, out Utf8StringSequence json)
{
    json = new Utf8StringSequence(buffer);
    return json.StartsWith("{"u8) && json.EndsWith("}"u8);
}
```

#### String Comparison Optimization / 文字列比較最適化

```csharp
// Fast comparison without string allocation
bool AreEqual(Utf8StringMemory a, Utf8StringMemory b)
{
    return a.SequenceEqual(b);
}
```

#### Dictionary Lookups with Utf8StringComparer / Utf8StringComparer を使った辞書検索

Use `Utf8StringComparer` to efficiently store `Utf8StringMemory` keys in dictionaries and look them up with `Utf8StringSpan` to avoid allocations:

`Utf8StringComparer` を使用して、`Utf8StringMemory` キーを辞書に効率的に格納し、`Utf8StringSpan` で検索することで割り当てを回避できます：

```csharp
// Store Utf8StringMemory keys, look up with Utf8StringSpan (zero-allocation lookup)
// Utf8StringMemory キーを格納し、Utf8StringSpan で検索（ゼロ割り当て検索）
var dict = new Dictionary<Utf8StringMemory, int>(Utf8StringComparer.Ordinal);
dict.Add(Encoding.UTF8.GetBytes("hello"), 1);
dict.Add(Encoding.UTF8.GetBytes("world"), 2);

// Get alternate lookup for Utf8StringSpan - no need to allocate Utf8StringMemory for lookup
// Utf8StringSpan の代替ルックアップを取得 - 検索用に Utf8StringMemory を割り当てる必要はありません
var lookup = dict.GetAlternateLookup<Utf8StringSpan>();

// Search without allocation - perfect for stack-allocated spans
// 割り当てなしで検索 - スタック割り当てスパンに最適
Span<byte> buffer = stackalloc byte[5];
"hello"u8.CopyTo(buffer);
int value = lookup[new Utf8StringSpan(buffer)];  // Returns 1
```

This pattern is ideal for high-performance scenarios where you store UTF-8 data in a dictionary but need to query it frequently using stack-allocated spans without incurring heap allocations.

このパターンは、辞書に UTF-8 データを格納しつつ、ヒープ割り当てを発生させずにスタック割り当てスパンで頻繁にクエリを実行する高性能シナリオに最適です。

### String Operations / 文字列操作

#### Search Operations / 検索操作

```csharp
Utf8StringMemory text =  Utf8String.Convert("Hello, World!");

// Find position
int index = text.IndexOf((byte)'W');  // Returns 7
int lastIndex = text.LastIndexOf((byte)'l');  // Returns 10

// Check prefixes/suffixes
bool startsWithHello = text.StartsWith( Utf8String.Convert("Hello"));
bool endsWithWorld = text.EndsWith( Utf8String.Convert("World!"));

// Contains check
bool contains = text.Contains( Utf8String.Convert("World"));
```

#### Manipulation Operations / 操作

```csharp
Utf8StringMemory text =  Utf8String.Convert("  Hello, World!  ");

// Trim operations
Utf8StringMemory trimmed = text.Trim();  // "Hello, World!"
Utf8StringMemory trimmedStart = text.TrimStart();  // "Hello, World!  "
Utf8StringMemory trimmedEnd = text.TrimEnd();  // "  Hello, World!"

// Replace
Utf8StringMemory replaced = text.Replace(
     Utf8String.Convert("World"),
     Utf8String.Convert("C#")
);  // "  Hello, C#!  "

// Split
Utf8StringMemory[] parts = text.Split( Utf8String.Convert(", "));
// ["Hello", "World!"]
```

#### Case Conversion / 大文字小文字変換

```csharp
Utf8StringMemory text =  Utf8String.Convert("Hello, WORLD!");

// ASCII case conversion (only affects ASCII characters)
Utf8StringMemory upper = text.ToUpperAscii();  // "HELLO, WORLD!"
Utf8StringMemory lower = text.ToLowerAscii();  // "hello, world!"
```
