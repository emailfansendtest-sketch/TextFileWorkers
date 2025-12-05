using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.CreateChunksPhase.Models
{
    /// <summary>
    /// Represents a batch of records that will be sorted and written as a single run file.
    /// </summary>
    public sealed class ChunkJob : IJob
    {
        /// <summary>
        /// Records contained in this chunk. Ownership of the record text buffers belongs
        /// to the job runner, which is responsible for returning them to the pool.
        /// </summary>
        public required List<Record> Records { get; init; }
    }
}
