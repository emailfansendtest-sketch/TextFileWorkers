
namespace TextFileGenerator.MergePartsPhase
{
    /// <summary>
    /// Phase 2 contract: concatenate previously generated part files into one output file.
    /// </summary>
    public interface IPartMergePhaseRunner
    {
        /// <summary>
        /// Concatenates <paramref name="parts"/> into a temporary final file and returns its path.
        /// </summary>
        /// <param name="parts">Paths of part files in the order they should be concatenated.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Path of the temporary final file.</returns>
        Task<string> RunAsync( List<string> parts, CancellationToken ct );
    }
}
