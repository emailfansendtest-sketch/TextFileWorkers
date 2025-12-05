
namespace TextFileSorter.MergeChunksPhase.Interfaces
{
    /// <summary>
    /// Coordinates the multi-pass merge of sorted run files into a single final output run.
    /// </summary>
    public interface ISorterChunkMergePhaseRunner
    {
        /// <summary>
        /// Runs the merge phase given the paths of run files produced by phase 1,
        /// returning the path of the final merged run.
        /// </summary>
        Task<string> RunAsync( List<string> previousPhaseRuns,
            CancellationToken ct );
    }
}
