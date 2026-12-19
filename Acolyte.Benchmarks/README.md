# Assertion benchmarks

Run from the repository root with the .NET 10 SDK. This project has no package output.

```shell
dotnet run -c Release --project Acolyte.Benchmarks -- --list flat
dotnet run -c Release --project Acolyte.Benchmarks -- --filter "*EnumBenchmarks*" --job Dry
dotnet run -c Release --project Acolyte.Benchmarks -- --filter "*EnumBenchmarks*" --allStats
```

Use `"*CollectionBenchmarks*"` for arrays and dictionaries. For early failures, use `"*EarlyDuplicateBenchmarks*"`.
The failure time includes exception handling. Use `"*LargeArrayBenchmarks*"` to check growth beyond the reservation limit. To cover iterators and small values, use `"*SequenceBenchmarks*"` and `"*ScalarBenchmarks*"`.
The suite samples each C# guard family. It does not time every overload.
Record the revision, operating system, CPU, SDK and runtime. Run one job at a time. Compare the same inputs and settings across revisions.
The memory column measures allocations during the operation.

## Enum checks

Setup verifies the results and exception details before timing successful calls.
The byte cases cover all 256 inputs. The wider enums sample low values and selected high bits.
Each flags fixture measures a named constant and an unnamed combination.

- `Guard` calls the library.
- `NoCache` reads the attribute on each call and loads the declared flags each time.
- `NamedFirst` tries an exact name before the same uncached scan.
- `CachedValues` keeps the declared flags and scans them for each combination.

For plain enums each method uses `Enum.IsDefined`. The comparison measures the extra work to choose a validation rule.
For flags the two cached methods differ in how they recognize an unnamed combination.

## First call

Start a fresh process for each sample after the Release build.

```shell
dotnet Acolyte.Benchmarks/bin/Release/net10.0/Acolyte.Benchmarks.dll --first Independent Guard
```

Repeat each case in 12 processes and reverse the method order on each pass.
The probe loads the library with another enum before the measurement.
It checks the value 7. Choose `Plain`, `Independent` or `Overlap` and one of the four methods above.
Each row gives the enum, method, elapsed time in 100 ns units and bytes allocated on the current thread.
The interval includes the first invocation and runtime initialization inside the call.
It excludes process startup. Do not compare this value directly with a warm call.
