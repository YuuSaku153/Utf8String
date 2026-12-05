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
