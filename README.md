# TextFileWorkers

**External-memory text file generation and sorting in C# / .NET 9.**

TextFileWorkers is a solution to a technical programming assignment: generate large text files and sort files that may be too large to fit into RAM. The implementation focuses on **external sorting**, **bounded work queues**, **buffer reuse**, and **testable components** rather than loading an entire file into memory.

The repository contains two command-line applications:

- **TextFileGenerator** — generates test data of a requested approximate size, with configurable duplicate text values and optional very long lines.
- **TextFileSorter** — sorts records by their **text** first and their **numeric value** second, using sorted intermediate runs and a multi-pass k-way merge.

Both applications share utilities in the `Common` project.

## Input and output format

Each record occupies one line:

```text
<non-negative integer>. <text>
```

For example, given this input:

```text
15. Banana
9. Apple
2. Banana
7. Apple
```

The sorted result is:

```text
7. Apple
9. Apple
2. Banana
15. Banana
```

**Ordering:** text is compared first (by default using case-sensitive `StringComparison.Ordinal`); numbers are compared in ascending order when the text is equal. The numeric field is parsed as an unsigned 64-bit integer. The sorter writes records back in the canonical `number. text` format; it does not preserve every detail of the original line formatting.

## Requirements

- **.NET 9 SDK** to build and run the solution.
- Enough disk space for the input, output, and intermediate files. For large workloads, use a temporary directory on a drive with sufficient free space.

No database or external service is required.

## Quick start

Run these commands from the repository root. The commands work in PowerShell; the `dotnet` arguments are also suitable for other shells.

**1. Build the solution**

```powershell
dotnet restore TextFileWorkers.sln
dotnet build TextFileWorkers.sln -c Release
```

**2. Generate a sample file**

```powershell
dotnet run --project TextFileGenerator/TextFileGenerator.csproj -c Release -- --output sample-input.txt --size 50MiB --temp ./generator-temp --dup-rate 0.85
```

The generator writes `sample-input.txt`. Its `--size` argument is a target, not a guarantee of an exact byte count.

**3. Sort the generated file**

```powershell
dotnet run --project TextFileSorter/TextFileSorter.csproj -c Release -- --input sample-input.txt --output sample-sorted.txt --temp-dir ./sort-work --memory-mb 128 --create-dop 2 --merge-dop 2
```

The sorted output is written to `sample-sorted.txt`.

> **Temporary workspace:** The sorter creates a fresh `sort_<guid>` subdirectory under `--temp-dir` for each run. Only that subdirectory is removed (best effort), including after failures or cancellation. The supplied base directory and its existing contents are preserved. After abrupt process termination, orphan workspaces may remain and require manual cleanup.

### Generating stress-test data

The generator can inject occasional multi-megabyte lines to exercise long-line handling:

```powershell
dotnet run --project TextFileGenerator/TextFileGenerator.csproj -c Release -- --output long-lines.txt --size 500MiB --temp ./generator-temp --long-lines --long-rate 0.002 --long-min 4MiB --long-max 8MiB
```

Start with smaller files before increasing the size. Large-line mode can substantially increase memory and disk I/O requirements.

## How it works

### File generation

1. Divide the requested output size among part-generation jobs.
2. Generate records in parallel using a deterministic-seed pseudo-random generator and a configurable pool of repeated text tokens.
3. Render text in chunks rather than constructing a single very large string, including in long-line mode.
4. Write separate temporary part files and concatenate them into the output file.

The temporary part files are created under a run-specific subdirectory of `--temp`.

### External sorting

```text
Input text file
      |
      v
Read, parse, and batch records
      |
      v
Sort each in-memory batch  --+--> temporary sorted runs
                                 |
                                 v
                          Multi-pass k-way merge
                          (priority queue)
                                 |
                                 v
                           Sorted output file
```

**Phase 1 — run creation:** The sorter reads records sequentially, parses the numeric and textual fields, and accumulates records until an **estimated** memory budget is reached. Each batch is then sorted and written as a separate run file. Bounded producer/consumer job queues support controlled parallel work.

**Phase 2 — merge:** Sorted runs are merged in groups. A `PriorityQueue` selects the smallest current record across the active input runs. If there are more runs than the configured merge fan-in, the process repeats across multiple passes until one sorted file remains.

This avoids having to keep the entire input file in memory at once.

### Memory-management choices

- `Span<char>` and `ReadOnlySpan<char>` are used for parsing and comparing text without unnecessary intermediate strings.
- Pooled character buffers are reused for records and line reading.
- Lines spanning input buffers are reconstructed using a separate long-line buffer mechanism.
- Large buffers can be excluded from pooling to avoid retaining oversized allocations.
- Bounded `Channel<T>` job queues limit how much pending work can be enqueued.

**The `--memory-mb` setting is not a strict process-wide memory cap.** It controls the *estimated* size of a batch during run creation. Concurrent jobs, queued batches, I/O buffers, the merge phase, and exceptionally long lines can increase peak memory consumption beyond that figure.

## Command-line options

All examples use the actual option names accepted by the argument parsers. Both programs also load defaults from their respective `appsettings.json` files; command-line arguments override those values.

### TextFileGenerator

| Option | Purpose |
| --- | --- |
| `--output`, `-o` | **Required.** Generated output file. |
| `--size`, `-s` | **Required.** Target size, e.g. `500MB`, `1GiB`, `100GB`. |
| `--temp` | Base directory for run-specific temporary files. |
| `--dop` | Number of concurrent part-generation jobs. |
| `--queue-capacity` | Capacity of the generation job queue. |
| `--dup-pool` | Number of reusable text tokens. |
| `--dup-rate` | Probability of reusing a token, from `0` to `1`. |
| `--min-len`, `--max-len` | Range of ordinary text lengths. |
| `--min-number`, `--max-number` | Bounds for the generated numeric field. |
| `--seed` | Base seed for pseudo-random generation. |
| `--long-lines` | Enable occasional very long lines. |
| `--long-rate` | Probability of generating a very long line. |
| `--long-min`, `--long-max` | Minimum and maximum long-line text sizes. |
| `--encoding` | `utf8` (default) or `utf16le`. |
| `--crlf` | Write CRLF instead of LF line endings. |

Additional tuning options include `--file-buffer-chars` and `--chunk-chars`.

### TextFileSorter

| Option | Purpose |
| --- | --- |
| `--input`, `-i` | **Required.** File to sort. |
| `--output`, `-o` | **Required.** Destination file. |
| `--temp-dir`, `--temp` | Base directory for per-run temporary workspaces. The base and unrelated files are preserved. |
| `--memory-mb` | Approximate run-creation batch memory budget, in MiB (default: `512`); not a process-level cap. |
| `--create-dop` | Parallel workers for initial run creation. |
| `--create-queue` | Queue capacity for initial run creation. |
| `--merge-dop` | Parallel workers for merge jobs. |
| `--merge-queue` | Merge job queue capacity. |
| `--max-merge-degree` | Maximum number of runs combined by one merge job (default: `64`). |
| `--comparison` | Text comparison, e.g. `Ordinal` or `OrdinalIgnoreCase`. |
| `--encoding` | `utf8` (default) or `utf16le`. |
| `--short-line-cap` | Capacity of the small-line buffer, in characters. |
| `--record-capacity` | Initial record-list capacity for a batch. |

Additional controls include `--file-buffer-chars`, `--max-retained-long-line-chars`, and `--max-pooled-text-chars`.

The built-in help uses the same `--input`/`-i` and `--output`/`-o` syntax shown above. The sorter also accepts `--crlf` to write CRLF line endings (LF remains the default).

## Tests

The solution includes xUnit test projects for both applications:

- `TextFileGenerator.UnitTests` — size parsing, token generation, part creation/concatenation, and generator orchestration.
- `TextFileSorter.UnitTests` — line reading, buffer handling, chunk creation, run merging, and sorting components.

Run all tests with:

```powershell
dotnet test TextFileWorkers.sln -c Release
```

Tests cover individual algorithms and orchestration behavior; they are **not** a substitute for benchmarking or end-to-end validation with very large input files.

## Project structure

```text
TextFileWorkers.sln
├── Common/                    Shared CLI, I/O, pooling, and job scheduling
├── TextFileGenerator/         Console app: generation and part concatenation
├── TextFileGenerator.UnitTests/
├── TextFileSorter/            Console app: sorted-run creation and merging
└── TextFileSorter.UnitTests/
```

Both applications use Microsoft.Extensions.Hosting and dependency injection. Work is separated into phase runners, individual jobs, factories, I/O abstractions, and reusable components to make algorithms testable without writing enormous files in every test.

## Limitations and operational notes

- **No published throughput or 100 GB completion claim:** the design is intended for data larger than available RAM, but performance and maximum tested size depend on the machine and have not been documented with reproducible benchmarks here.
- **Temporary disk usage:** generating parts and sorting/merging runs require additional free disk space. Provide headroom beyond the size of the input and final output.
- **Approximate memory budget:** the batch limit does not restrict overall process memory or prevent allocations for very long individual records.
- **Output formatting:** the sorter reconstructs `number. text` lines and normally writes LF line endings. The `--crlf` option changes the output to CRLF; LF remains the default.
- **Configuration defaults:** the checked-in `appsettings.json` files include Windows-style example paths. Supplying explicit input, output, and temporary paths on the command line is recommended.

## Development context

This project originated as a programming test task and was developed with AI assistance for discussing approaches, drafting and refactoring implementations, and reviewing test ideas. AI-generated proposals were treated as code to inspect and validate, not as automatically correct solutions.
