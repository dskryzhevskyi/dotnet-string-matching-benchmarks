# String Pattern Matching in .NET 10

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
![C# 14](https://img.shields.io/badge/C%23-14-239120)
[![BenchmarkDotNet 0.15.8](https://img.shields.io/badge/BenchmarkDotNet-0.15.8-E68013)](https://www.nuget.org/packages/BenchmarkDotNet/0.15.8)

Comparison of 9 ways to check whether a string starts with `'a'` and ends with `'m'` (`StartsWith`, `EndsWith`, indexers, list pattern, `Span`, compiled `Regex`, and `GeneratedRegex`) across 5 inputs in .NET 10 / C# 14 with `BenchmarkDotNet 0.15.8`. Preserves the first experiment from [String Pattern Matching in .NET 10: What’s Faster?](https://skrz.pro/evaluating-string-pattern-matching-in-net/) by [Dmytro Skryzhevskyi](https://skryzhevskyi.com/).

## Run the benchmarks

From `original/string-pattern-matching-net10`, outside the debugger:

```shell
dotnet run -c Release
```

Reports are written to `BenchmarkDotNet.Artifacts/results/`. Baseline: `UseMethodsOrdinal`, job: `ShortRunJob` (45 cases).

## Check correctness

```shell
dotnet run --project checks -c Release
```

Runs `Setup()` and verifies the Boolean return value of all 9 methods across all 5 inputs. On Windows CI, this is executed by `.github/workflows/verify-original-pattern-matching.yml` in the repository root (with `working-directory: original/string-pattern-matching-net10`), without measuring performance.

| Parameter | Value | Expected |
| --- | --- | --- |
| `""` | Empty string | `false` |
| `a@m` | Three characters | `true` |
| `admin@company.com` | Longer match | `true` |
| `LONG_EMAIL` | `'a' + 2000 'n' + 'm'` | `true` |
| `wrong_start_and_end` | Fails boundary checks | `false` |

## Semantic caveats

All methods agree on the five inputs above, but can disagree on others. For example, `^a.*m$` does not match `"\n"` with `.` and can accept `"am\n"` because of `$`; the list pattern `['a', .., 'm']` behaves differently.

## Artifacts and measurements

* `article/results.csv` — published numbers (45 rows)
* `article/UseListPattern.asm` — annotated x64 assembly for `UseListPattern`
* Original run: .NET 10, Windows 11 Pro x64, Intel Core i7-1255U, 40 GB RAM; noisy rows like `ViaCharMethods` on `LONG_EMAIL` (`0.009 ± 0.016 ns`) are too noisy to support speedup claims

## Files

* `Program.cs` — benchmark source
* `StringPatternMatching.csproj` — console project (.NET 10, `RestorePackagesWithLockFile`)
* `global.json` — pins SDK `10.0.100` (`latestFeature`)
* `packages.lock.json` — locked dependencies (`BenchmarkDotNet 0.15.8`)
* `checks/` — standalone check for all 45 cases
* `.github/workflows/verify-original-pattern-matching.yml` (repo root) — Release build and correctness check[cite: 3]