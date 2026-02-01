
namespace TextFileGenerator.MergePartsPhase
{
    /// <summary>
    /// Phase 2 contract: build a temporary final output file by concatenating all generated part files.
    /// Implementations are responsible for choosing a deterministic merge order.
    /// </summary>
    public interface IPartMergePhaseRunner
    {
        /// <summary>
        /// Produces a temporary final file by concatenating the specified part files.
        /// Implementations may sort <paramref name="parts"/> (e.g., ordinal by path) to ensure deterministic
        /// merge order regardless of the input list order.
        /// </summary>
        /// <param name="parts">
        /// Paths of part files to merge. The caller-supplied order may be ignored if the implementation
        /// enforces its own deterministic ordering.
        /// </param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Path of the temporary final file.</returns>
        Task<string> RunAsync( List<string> parts, CancellationToken ct );
    }
}
