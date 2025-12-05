using System.Text;

namespace TextFileGenerator.Options
{
    /// <summary>
    /// Command-line configurable settings for the test-file generator.
    /// Produces a large text file where each line is "<Number>. <String>" followed by a newline.
    /// Supports generating many duplicate strings (via a token pool) and an optional mode
    /// that injects very long lines (multi-MB+ string payloads) without allocating huge strings.
    /// </summary>
    public sealed class GeneratorOptions
    {
        /// <summary>
        /// Configuration section key used when binding this options type.
        /// </summary>
        public const string ConfigKey = "Options";

        /// <summary>
        /// Output file path to create.
        /// Required.
        /// </summary>
        public string OutputPath { get; set; } = string.Empty;

        /// <summary>
        /// Target output file size in bytes. The generator will stop before exceeding this size (within one line).
        /// Required.
        /// </summary>
        public long TargetSizeBytes { get; set; }

        /// <summary>
        /// Base directory used to create a run-scoped temporary directory for intermediate part files.
        /// Defaults to the OS temp folder.
        /// </summary>
        public string TempBaseDirectory { get; set; } = Path.GetTempPath();

        /// <summary>
        /// Degree of parallelism (number of part writers) used during the "create parts" phase.
        /// Defaults to Environment.ProcessorCount - 1 (min 1).
        /// </summary>
        public int DegreeOfParallelism { get; set; } = Math.Max( 1, Environment.ProcessorCount - 1 );

        /// <summary>
        /// Bounded queue capacity for the internal job channel.
        /// If &lt;= 0, a sensible default (2 * DOP) is applied.
        /// </summary>
        public int QueueCapacity { get; set; }

        /// <summary>
        /// File IO buffer size in characters for StreamWriter / StreamReader-like operations.
        /// This mirrors the sorter's FileBufferChars concept.
        /// </summary>
        public int FileBufferChars { get; set; } = 64 * 1024;

        /// <summary>
        /// Minimum generated text length (chars) for normal (non-long) lines.
        /// </summary>
        public int MinTextLen { get; set; } = 8;

        /// <summary>
        /// Maximum generated text length (chars) for normal (non-long) lines.
        /// </summary>
        public int MaxTextLen { get; set; } = 40;

        /// <summary>
        /// Size of the duplicate token pool. Strings are frequently selected from this pool to guarantee duplicates.
        /// </summary>
        public int DuplicatePoolSize { get; set; } = 10_000;

        /// <summary>
        /// Probability (0..1) that a normal line's string comes from the duplicate pool.
        /// Higher values produce more duplicates.
        /// </summary>
        public double DuplicateRate { get; set; } = 0.85;

        /// <summary>
        /// Chunk size (chars) used to render text into the writer.
        /// Larger chunks reduce overhead; smaller chunks reduce transient working set peak.
        /// </summary>
        public int TextChunkChars { get; set; } = 16 * 1024;

        /// <summary>
        /// If true, lines terminate with CRLF; otherwise they terminate with LF.
        /// </summary>
        public bool UseCrlf { get; set; }

        /// <summary>
        /// Minimum random number (inclusive) used for the "<Number>" part.
        /// </summary>
        public ulong MinNumber { get; set; } = 0;

        /// <summary>
        /// Maximum random number (inclusive) used for the "<Number>" part.
        /// </summary>
        public ulong MaxNumber { get; set; } = long.MaxValue;

        /// <summary>
        /// Deterministic seed used as the base seed for generation.
        /// </summary>
        public ulong Seed { get; set; } = 0xC0FFEEuL;

        /// <summary>
        /// Enables injecting very long lines (multi-MB+) into the output.
        /// Long line text is rendered in chunks so no giant string allocations are required.
        /// </summary>
        public bool EnableVeryLongLines { get; set; }

        /// <summary>
        /// Probability (0..1) that a generated line will be a very long line.
        /// </summary>
        public double VeryLongLineRate { get; set; } = 0.001; // 0.1%

        /// <summary>
        /// Minimum long-line text length in bytes. Converted conservatively to chars for ASCII UTF-8 rendering.
        /// </summary>
        public long VeryLongMinBytes { get; set; } = 4L * 1024 * 1024;

        /// <summary>
        /// Maximum long-line text length in bytes. Converted conservatively to chars for ASCII UTF-8 rendering.
        /// </summary>
        public long VeryLongMaxBytes { get; set; } = 16L * 1024 * 1024;

        /// <summary>
        /// Output encoding used for parts and final file.
        /// Prefer UTF-8 without BOM when concatenating part files.
        /// </summary>
        public Encoding Encoding { get; set; } = new UTF8Encoding( encoderShouldEmitUTF8Identifier: false );
    }
}
