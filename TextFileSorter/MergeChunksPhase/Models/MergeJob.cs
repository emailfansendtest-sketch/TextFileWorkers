
using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.MergeChunksPhase.Models
{
    /// <summary>
    /// Merge job describing a group of input runs to merge into a single output run file.
    /// </summary>
    public sealed class MergeJob : IJob
    {
        /// <summary>Paths of the input run files participating in this merge.</summary>
        public required List<string> InputRuns { get; init; }

        /// <summary>Path of the output run file that will contain the merged result.</summary>
        public required string OutputRun { get; init; }
    }
}
