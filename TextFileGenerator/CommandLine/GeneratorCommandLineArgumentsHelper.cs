
namespace TextFileGenerator.CommandLine
{
    /// <summary>
    /// Contains user-facing help text shown when command-line parsing fails.
    /// </summary>
    internal static class GeneratorCommandLineArgumentsHelper
    {
        public const string DescriptionBlock = 
@"Invalid command-line arguments.

Usage:
  generator --output <path> --size <bytes|KB|MB|GB|TB|KiB|MiB|GiB|TiB> [options]

Required:
  --output, -o           Output file path to create.
  --size,   -s           Target file size (e.g. 100GB, 5GiB, 500MiB).

Options:
  --temp <dir>           Base directory for temp workspace (default: OS temp).
  --dop <n>              Degree of parallelism (default: CPU-1).
  --queue-capacity <n>   Job queue capacity (default: 2*dop).
  --file-buffer-chars <n>StreamWriter/FileStream buffer size in chars (default: 65536).
  --encoding <utf8|utf16le>
                         Output encoding (default: utf8, no BOM).
  --dup-pool <n>         Duplicate token pool size (default: 10000).
  --dup-rate <0..1>      Probability of selecting token from pool (default: 0.85).
  --min-len <n>          Min normal string length in chars (default: 8).
  --max-len <n>          Max normal string length in chars (default: 40).
  --chunk-chars <n>      Text rendering chunk size in chars (default: 16384).
  --crlf                 Use CRLF line endings (default: LF).
  --seed <u64>           Deterministic seed (default: 0xC0FFEE).

Very long lines mode:
  --long-lines           Enable injection of very long lines.
  --long-rate <0..1>     Probability of a very long line (default: 0.001).
  --long-min <size>      Min long line text size (default: 4MiB).
  --long-max <size>      Max long line text size (default: 16MiB).

Examples:
  generator -o data.txt -s 5GiB --dup-rate 0.9 --dup-pool 20000
  generator -o data.txt -s 2GiB --long-lines --long-rate 0.002 --long-min 8MiB --long-max 32MiB
";
    }
}
