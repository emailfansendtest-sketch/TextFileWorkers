namespace TextFileSorter.CommandLine
{
    /// <summary>Provides user-facing usage/help for the sorter application.</summary>
    internal static class SorterCommandLineDescriptionHelper
    {
        public const string DescriptionBlock =
@"Invalid command-line arguments.

Usage:
  sorter --input <path> --output <path> [options]

Required:
  --input, -i <path>     Input file containing 'Number. Text' records.
  --output, -o <path>    Destination file for sorted records.

Options:
  --temp-dir, --temp <path>
                         Base directory for per-run temporary workspaces.
                         Default is taken from configuration or the system temp directory.
                         The base directory and any pre-existing files are preserved.
  --memory-mb <n>        Estimated record-batch memory budget in MiB (default: 512).
                         NOT a process-wide hard memory limit.
  --short-line-cap <n>   Short line buffer capacity in chars (default: 4096).
  --file-buffer-chars <n> File I/O buffer size in chars (default: 65536).
  --record-capacity <n>  Initial record list capacity (default: 131072).
  --max-merge-degree <n> Max fan-in for merge passes (default: 64).
  --max-retained-long-line-chars <n>
                         Upper bound for retained long line buffers (default: 1000000).
  --max-pooled-text-chars <n>
                         Upper bound for pooled text buffers (default: 1000000).
  --create-dop <n>       Degree of parallelism for initial runs (0 = auto).
  --create-queue <n>     Queue capacity for create phase (default: 8).
  --merge-dop <n>        Degree of parallelism for merge (default: 1).
  --merge-queue <n>      Queue capacity for merge phase (default: 16).
  --encoding <name>      utf8, utf16le, utf16be, utf32le, utf32be (default: utf8).
  --comparison <name>    Ordinal, OrdinalIgnoreCase, InvariantCulture,
                         InvariantCultureIgnoreCase, CurrentCulture,
                         CurrentCultureIgnoreCase (default: Ordinal).
  --crlf                 Write CRLF rather than LF line endings.

Example:
  sorter --input input.txt --output output.txt --temp-dir ./sort-work --memory-mb 128 --crlf
";
    }
}
