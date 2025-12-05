
namespace TextFileGenerator.App
{
    /// <summary>
    /// High-level entry point for generating a large test file in the "<Number>. <String>" format.
    /// </summary>
    public interface IExternalGenerator
    {
        /// <summary>
        /// Runs the generation process.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        Task GenerateAsync( CancellationToken ct );
    }
}
