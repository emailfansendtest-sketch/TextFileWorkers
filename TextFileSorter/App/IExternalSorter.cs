
namespace TextFileSorter.App
{
    /// <summary>
    /// High-level entry point that runs the complete two-phase external sort:
    /// splits the input into sorted runs, merges those runs, and finalizes the output.
    /// </summary>
    public interface IExternalSorter
    {
        /// <summary>
        /// Executes the full external sort for the configured input and output paths.
        /// </summary>
        Task SortAsync( CancellationToken ct );
    }
}