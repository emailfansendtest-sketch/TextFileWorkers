using System.Text;

namespace TextFileSorter
{
    /// <summary>
    /// Application-level configuration for the external sorting pipeline.
    /// Values are typically bound from configuration using the <see cref="ConfigKey"/>.
    /// </summary>
    public sealed class SorterOptions
    {
        /// <summary>
        /// Configuration section key used when binding this options type.
        /// </summary>
        public const string ConfigKey = "Options";

        /// <summary>
        /// Input file path to use as the source of unsorted data.
        /// Required.
        /// </summary>
        public string InputPath { get; set; } = string.Empty;

        /// <summary>
        /// Output file path to save the sorted data to.
        /// Required.
        /// </summary>
        public string OutputPath { get; set; } = string.Empty;

        /// <summary>
        /// Base directory under which a unique sort-specific workspace is created.
        /// The base directory itself is never deleted by the sorter.
        /// </summary>
        public required string TempDirectory { get; set; }

        /// <summary>
        /// Approximate memory limit (in megabytes) used by the producer
        /// when batching records before flushing them as a run.
        /// </summary>
        public int MemoryLimitMb { get; set; } = 512;

        /// <summary>
        /// Maximum size of "short" lines, in characters, that will use the small-line pool.
        /// </summary>
        public int ShortLineCapacityChars { get; set; } = 4096;

        /// <summary>
        /// Size of the char buffer used when reading and writing files.
        /// </summary>
        public int FileBufferChars { get; set; } = 64 * 1024;

        /// <summary>
        /// Initial capacity (in records) for in-memory batches that are sorted into runs.
        /// </summary>
        public int RecordCapacity { get; set; } = 128 * 1024;

        /// <summary>
        /// Maximum number of input runs merged in a single merge job.
        /// </summary>
        public int MaxMergeDegree { get; set; } = 64;

        /// <summary>
        /// Maximum size of a "long" line that the long-line pool will keep renting.
        /// Longer lines are allowed but their buffers will not be returned to the pool.
        /// </summary>
        public int MaxRetainedLongLineChars { get; set; } = 1_000_000;

        /// <summary>
        /// Maximum char array length that is returned to the shared text buffer pool.
        /// Larger arrays are dropped on the floor to avoid pool bloat.
        /// </summary>
        public int MaxPooledTextChars { get; set; } = 1_000_000;

        /// <summary>
        /// If true, lines terminate with CRLF; otherwise they terminate with LF.
        /// </summary>
        public bool UseCrlf { get; set; }

        /// <summary>
        /// Degree of parallelism used by the chunk creation phase.
        /// When zero, it is derived from the number of processors.
        /// </summary>
        public int CreateDegreeOfParallelism { get; set; }

        /// <summary>
        /// Capacity of the job queue used by the chunk creation phase.
        /// </summary>
        public int CreateQueueCapacity { get; set; } = 2 * 4;

        /// <summary>
        /// Degree of parallelism used by the merge phase.
        /// When zero, it is derived from the number of processors.
        /// </summary>
        public int MergeDegreeOfParallelism { get; set; } = 1;

        /// <summary>
        /// Capacity of the job queue used by the merge phase.
        /// </summary>
        public int MergeQueueCapacity { get; set; } = 16;

        /// <summary>
        /// Text encoding used for reading and writing all files in the pipeline.
        /// </summary>
        public Encoding Encoding { get; set; } = new UTF8Encoding( encoderShouldEmitUTF8Identifier: false );

        /// <summary>
        /// String comparison used when comparing the textual part of each line.
        /// </summary>
        public StringComparison Comparison { get; set; } = StringComparison.Ordinal;
    }
}
