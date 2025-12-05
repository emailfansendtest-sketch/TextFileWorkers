using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.Setup;

namespace TextFileSorter.CreateChunksPhase.Interfaces
{
    /// <summary>
    /// Settings used by the chunk creation phase (phase 1).
    /// Includes runtime knobs plus record comparison and buffer limits.
    /// </summary>
    public interface ISorterChunkCreationPhaseSettings : IRuntimeSettings
    {
        /// <summary>Comparer used to sort records inside each run.</summary>
        IComparer<Record> Comparer { get; }

        /// <summary>
        /// Approximate memory budget in bytes used by the producer before
        /// flushing a batch of records as a separate run.
        /// </summary>
        long ProducerMemoryLimitBytes { get; }

        /// <summary>Initial capacity of the in-memory record list.</summary>
        int RecordCapacity { get; }

        /// <summary>Path of the input file being processed.</summary>
        string InputPath { get; set; }

        /// <summary>
        /// Maximum text buffer length that should be returned to the shared pool.
        /// Larger buffers are dropped instead of being pooled.
        /// </summary>
        int MaxPooledTextChars { get; }
    }
}
