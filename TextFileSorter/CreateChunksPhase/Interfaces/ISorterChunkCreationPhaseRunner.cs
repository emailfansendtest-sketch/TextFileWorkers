namespace TextFileSorter.CreateChunksPhase.Interfaces
{
    /// <summary>
    /// Orchestrates phase 1: reads the input file, batches lines into records, and
    /// schedules jobs that sort and write individual run files.
    /// </summary>
    public interface ISorterChunkCreationPhaseRunner
    {
        /// <summary>
        /// Runs the chunk creation phase and returns the paths of all run files produced.
        /// </summary>
        Task<IEnumerable<string>> RunAsync( CancellationToken ct );
    }
}
