# Utf8String.Benchmarks

`*Expansions` フォルダにある拡張メソッド（`Utf8StringSpan` / `Utf8StringMemory` / `Utf8StringSequence`）と、
同じ処理を行う `string` / `MemoryExtensions` の BCL メソッドを **BenchmarkDotNet** で計測し、
比較結果をコンソールに表示するプロジェクトです。

ライブラリ本体（`Utf8String`）とは分離されており、`IsPackable=false` なので NuGet パッケージには含まれません。

---

## 構成

| ファイル | 役割 |
| --- | --- |
| `Program.cs` | エントリーポイント。`--verify` / `--quick` を処理し、それ以外は BenchmarkDotNet へ渡します |
| `Scenario.cs` | テストデータ 3 種（ASCII 64B / ASCII 4KB / UTF-8 マルチバイト 2KB） |
| `Utf8VsStringBenchmarkBase.cs` | 共通フィクスチャ + `string` 側ベースライン 40 メソッド + カテゴリ定義 |
| `SpanVsStringBenchmarks.cs` | `Utf8StringSpanExpansions` の 40 メソッド |
| `MemoryVsStringBenchmarks.cs` | `Utf8StringMemoryExpansions` の 40 メソッド |
| `SequenceVsStringBenchmarks.cs` | `Utf8StringSequenceExpansions` の 40 メソッド |
| `Verification.cs` | 計測前に UTF-8 側と `string` 側の戻り値が一致するかを検証 |
| `Utf8VsStringConfig.cs` | Ratio をトレンド表示（`0.83x faster` 形式）にする設定 |

ケース数 = **40 演算 × 3 型 × 3 シナリオ = 360**。
各カテゴリ内に `string` 版が 1 つだけ存在し、それが `Baseline = true` です。

---

## 使い方

すべてリポジトリルートから実行します。

### 1. 妥当性チェック（数秒・おすすめ）

計測前に、UTF-8 版と `string` 版が同じ結果を返すかを確認します。

```powershell
dotnet run -c Release --project Utf8String.Benchmarks -- --verify
```

```
PASS: 288   FAIL: 0   INFO (multi-byte, expected to differ): 72
```

`INFO` は `Utf8-2KB`（日本語混在）のケースで、バイト位置と文字位置がそもそも違うために発生する
**想定内**の差分です。`FAIL` が 0 なら正常です。

### 2. 手動計測（アイドル時に実行）

```powershell
# 短時間版（Short ジョブ。まずこれで全体感を掴む）
dotnet run -c Release --project Utf8String.Benchmarks -- --quick

# 完全版（Default ジョブ。非常に時間がかかります）
dotnet run -c Release --project Utf8String.Benchmarks
```

### 3. 対象を絞る

BenchmarkDotNet の `--filter` は **`namespace.Type.Method`** のフル名前にマッチします。

```powershell
# IndexOfChar 系だけ（Span / Memory / Sequence の 3 型が対象）
dotnet run -c Release --project Utf8String.Benchmarks -- --filter '*IndexOfChar*'

# Dry ジョブで超簡易計測
dotnet run -c Release --project Utf8String.Benchmarks -- --job Dry --filter '*SplitChar*'

# シナリオを絞る（環境変数）
$env:UTF8BENCH_SCENARIOS = 'Ascii-64B'
dotnet run -c Release --project Utf8String.Benchmarks -- --filter '*Trim*'
Remove-Item Env:UTF8BENCH_SCENARIOS
```

利用可能な名前の一覧を出すには：

```powershell
dotnet run -c Release --project Utf8String.Benchmarks -- --list flat
```

### 4. 計測対象メソッド名（40 種）

`--filter '*名前*'` の `名前` には以下を使います。メソッド名は `Xxx_String`（ベースライン）と
`Xxx_Utf8`（拡張メソッド）のペアで、カテゴリ名と同じです。

```
IndexOfChar            LastIndexOfChar          IndexOfAnyChar
LastIndexOfAnyChar     IndexOfStringOrdinal     IndexOfStringCI
LastIndexOfStringOrdinal  LastIndexOfStringCI   IndexOfStringMiss
IndexOfRareChar        ContainsChar             ContainsStringOrdinal
ContainsStringCI       StartsWithOrdinal        EndsWithOrdinal
StartsWithCI           EndsWithCI               StartsWithAny
EndsWithAny            StartsWithAnyIndex       EndsWithAnyIndex
StartsWithAnyIndexCI   TrimPrefix               TrimSuffix
Trim                   TrimStart                TrimEnd
TrimChars              TrimSearchValues         AsciiToUpper
AsciiToLower           Replace                  PadLeft
PadRight               SplitChar                SplitString
SplitAny               SplitAnySearchValues     IsNullOrEmpty
IsNullOrWhiteSpace
```

---

## 結果の読み方

```
| Method                 | Categories             | Scenario  | Mean      | Ratio         | RatioSD | Allocated | Alloc Ratio |
|----------------------- |----------------------- |---------- |----------:|--------------:|--------:|----------:|------------:|
| IndexOfChar_Utf8       | Search.IndexOfChar     | Ascii-64B | 7.6869 ns |  6.35x slower |   0.08x |         - |          NA |
| IndexOfChar_String     | Search.IndexOfChar     | Ascii-64B | 1.2109 ns |      baseline |         |         - |          NA |
```

`Categories` 列は `ファミリー.演算名`（`Search.` / `Affix.` / `Trim.` / `Transform.` / `Split.` / `NullCheck.`）で表示されます。

* **`Ratio < 1.00x`（`faster`）= UTF-8 側の拡張メソッドの方が速い**
* **`Ratio > 1.00x`（`slower`）= `string` の方が速い**
* `Allocated` の `-` はアロケーション 0 バイトを意味します
* `Alloc Ratio` が `NA` は、ベースラインのアロケーションが 0 のため比が取れないだけです

---

## 比較の公平性について（重要な注記）

1. **エンコード/デコードは計測対象外**
   UTF-8 バイト配列と `string` は `[GlobalSetup]` で事前に用意しています。変換コストを含めた
   比較が必要な場合は、別途メソッドを追加してください。

2. **`Split*` は遅延評価 vs 配列確保の差がある**
   UTF-8 側の `Split` は列挙（イテレート）まで、`string.Split` は配列を返します。
   `SplitAnySearchValues` はゼロアロケーションの `Span.SplitAny` を使って片側だけ不利に
   ならないようにしています。

3. **`AsciiToUpper` / `AsciiToLower` は仕事量が異なります**
   ASCII 限定の大文字/小文字変換で、`ToUpperInvariant` / `LowerInvariant` のフル Unicode
   変換より処理が軽いです。参考値として読んでください。

4. **`PadLeft` / `PadRight` は単位が違います**
   UTF-8 側は **バイト数**、`string` 側は **文字数**でパディングします。

5. **`SearchValues<byte>` は先頭バイトのみで判定します**
   `Utf8SearchValues` は各文字の UTF-8 符号化の **1 バイト目**だけを使うため、
   マルチバイト文字では過剰マッチ（false positive）が起こります。`Utf8-2KB` シナリオで
   `SplitAnySearchValues` の結果数が変わる原因はこれです（実装上の既知の挙動）。

6. **`Sequence` 系は `ReadOnlySequence<byte>` の構築コストが乗る**
   1 セグメントの `ReadOnlySequence` を使っていますが、`Span` / `Memory` よりオーバーヘッドが
   乗る可能性があります。

---

## 実行時間の目安

* `--verify` : 数秒（全 360 ペア）
* `--quick`（Short ジョブ）: 実測で **約 12 秒 / ベンチマーク**。360 ケースで **約 70〜90 分**
* 既定ジョブ（完全版）: Short の 3〜5 倍かかるため **数時間**になります

アイドル時にまとめて実行するか、`--filter` と `UTF8BENCH_SCENARIOS` で分割して実行するのがおすすめです。例：

```powershell
# シナリオごとに分割
foreach ($s in 'Ascii-64B','Ascii-4KB','Utf8-2KB') {
  $env:UTF8BENCH_SCENARIOS = $s
  dotnet run -c Release --project Utf8String.Benchmarks -- --quick
}
Remove-Item Env:UTF8BENCH_SCENARIOS
```

実行中にマシンを占有したくない場合は、`--priority Low` を追加してください。

```powershell
dotnet run -c Release --project Utf8String.Benchmarks -- --priority Low --filter '*Trim*'
```
