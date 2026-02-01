
namespace TextFileGenerator.Utilities.IO
{
    /// <summary>
    /// Abstraction over filesystem paths and operations needed by generator phases.
    /// Encapsulates how output and temporary paths are constructed and how intermediate artifacts are managed.
    /// </summary>
    public interface IGeneratorFileSystemLayout
    {
        /// <summary>
        /// Gets the final output file path that the generator should produce.
        /// </summary>
        string OutputPath { get; }

        /// <summary>
        /// Gets the run-scoped temporary directory used for intermediate part files and the temporary final file.
        /// </summary>
        string TempDirectory { get; }

        /// <summary>
        /// Ensures the directory that contains <see cref="OutputPath"/> exists, creating it if necessary.
        /// Does not create the output file itself.
        /// </summary>
        void EnsureOutputDirectoryExists();

        /// <summary>
        /// Ensures <see cref="TempDirectory"/> exists, creating it if necessary.
        /// </summary>
        void EnsureTempDirectoryExists();

        /// <summary>
        /// Creates a path for an intermediate part file for the specified part index.
        /// </summary>
        /// <param name="partIndex">Logical part index used for naming and diagnostics.</param>
        /// <returns>A full file path where the part should be written.</returns>
        string CreatePartPath( int partIndex );

        /// <summary>
        /// Creates a path for a temporary "final" output file that will later replace <see cref="OutputPath"/>.
        /// </summary>
        /// <returns>A full file path where the merged final output should be written before finalizing.</returns>
        string CreateTempFinalPath();

        /// <summary>
        /// Replaces the current <see cref="OutputPath"/> with the specified temporary final file.
        /// Implementations typically delete an existing output file first and then move/rename <paramref name="tempFinalPath"/>.
        /// </summary>
        /// <param name="tempFinalPath">Path to the temporary final file that should become the final output.</param>
        void ReplaceFinal( string tempFinalPath );

        /// <summary>
        /// Attempts to remove <see cref="TempDirectory"/> and all its contents (best-effort cleanup).
        /// Implementations should tolerate failures (e.g., open handles) and avoid throwing.
        /// </summary>
        void TryRemoveTempDirectory();

        /// <summary>
        /// Attempts to delete the provided file paths (best-effort cleanup).
        /// Implementations should tolerate individual failures and avoid throwing.
        /// </summary>
        /// <param name="paths">File paths to delete.</param>
        void TryDeleteFiles( IEnumerable<string> paths );
    }
}
