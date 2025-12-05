
namespace TextFileSorter.CommandLine
{
    /// <summary>
    /// Provides the user-facing command-line usage/help text for the sorter application.
    /// </summary>
    internal static class SorterCommandLineDescriptionHelper
    {
        public const string DescriptionBlock =
@"Invalid command-line arguments.

Usage:
  sorter --temp-dir <path> [options] <inputFile> <outputFile>

Required:
  --temp-dir, --temp     Directory used for temporary run/merge files.
                         (Can also be provided via configuration.)

Options:
  --memory-mb <n>        Memory limit for in-memory records (default: 512).
  --short-line-cap <n>   Short line buffer capacity in chars (default: 4096).
  --file-buffer-chars <n>File IO buffer size in chars (default: 65536).
  --record-capacity <n>  Initial record list capacity (default: 131072).
  --max-merge-degree <n> Max fan-in for merge passes (default: 64).
  --max-retained-long-line-chars <n>
                         Upper bound for retained long line buffers (default: 1000000).
  --max-pooled-text-chars <n>
                         Upper bound for pooled text buffers (default: 1000000).
  --create-dop <n>       Degree of parallelism for initial-run creation (default: 0 = auto).
  --create-queue <n>     Queue capacity for create phase (default: 8).
  --merge-dop <n>        Degree of parallelism for merge phase (default: 1).
  --merge-queue <n>      Queue capacity for merge phase (default: 16).
  --encoding <utf8|utf16le|utf16be|utf32le|utf32be>
                         Text encoding to use when reading/writing (default: utf8, no BOM).
  --comparison <Ordinal|OrdinalIgnoreCase|InvariantCulture|InvariantCultureIgnoreCase|CurrentCulture|CurrentCultureIgnoreCase>
                         String comparison mode (default: Ordinal).

Example:
  sorter --temp-dir C:\temp\sort --memory-mb 2048 --create-dop 4 input.txt output.txt
";
    }
}
