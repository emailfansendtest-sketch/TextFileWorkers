
namespace TextFileGenerator.CreatePartsPhase
{
    /// <summary>
    /// Phase 1 contract: generate multiple part files whose concatenation reaches the target size.
    /// </summary>
    public interface IPartGenerationPhaseRunner
    {
        /// <summary>
        /// Executes the phase and returns produced part file paths.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        Task<IEnumerable<string>> RunAsync( CancellationToken ct );
    }
}
