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
Utf8StringMemory memory = Utf8StringMemory.Convert("Hello, World!");

// Create from byte array
byte[] utf8Bytes = Encoding.UTF8.GetBytes("日本語");
Utf8StringMemory japanese = new Utf8StringMemory(utf8Bytes);
```

#### Interpolated Strings / 補間文字列

```csharp
// Using interpolated strings
Utf8StringMemory formatted = Utf8String.Format($"Hello, {name}!");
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

### String Operations / 文字列操作

#### Search Operations / 検索操作

```csharp
Utf8StringMemory text = Utf8StringMemory.Convert("Hello, World!");

// Find position
int index = text.IndexOf((byte)'W');  // Returns 7
int lastIndex = text.LastIndexOf((byte)'l');  // Returns 10

// Check prefixes/suffixes
bool startsWithHello = text.StartsWith(Utf8StringMemory.Convert("Hello"));
bool endsWithWorld = text.EndsWith(Utf8StringMemory.Convert("World!"));

// Contains check
bool contains = text.Contains(Utf8StringMemory.Convert("World"));
```

#### Manipulation Operations / 操作

```csharp
Utf8StringMemory text = Utf8StringMemory.Convert("  Hello, World!  ");

// Trim operations
Utf8StringMemory trimmed = text.Trim();  // "Hello, World!"
Utf8StringMemory trimmedStart = text.TrimStart();  // "Hello, World!  "
Utf8StringMemory trimmedEnd = text.TrimEnd();  // "  Hello, World!"

// Replace
Utf8StringMemory replaced = text.Replace(
    Utf8StringMemory.Convert("World"),
    Utf8StringMemory.Convert("C#")
);  // "  Hello, C#!  "

// Split
Utf8StringMemory[] parts = text.Split(Utf8StringMemory.Convert(", "));
// ["Hello", "World!"]
```

#### Case Conversion / 大文字小文字変換

```csharp
Utf8StringMemory text = Utf8StringMemory.Convert("Hello, WORLD!");

// ASCII case conversion (only affects ASCII characters)
Utf8StringMemory upper = text.ToUpperAscii();  // "HELLO, WORLD!"
Utf8StringMemory lower = text.ToLowerAscii();  // "hello, world!"
```

---

## Project Structure / プロジェクト構造

```
Utf8String/
├── Utf8String/              # Core factory and utility classes
├── Utf8StringMemory/        # Immutable heap-allocated UTF-8 memory type
├── Utf8StringMemoryExpansions/  # Extension methods for Utf8StringMemory
├── Utf8StringSpan/          # Immutable stack-allocated UTF-8 span type
├── Utf8StringSpanExpansions/    # Extension methods for Utf8StringSpan
├── Utf8StringSequence/      # Immutable multi-segment UTF-8 sequence type
├── Utf8StringSequenceExpansions/# Extension methods for Utf8StringSequence
├── Utf8StringExpansions/    # Additional expansion methods
└── Utf8String.Tests/        # Comprehensive test project
```
