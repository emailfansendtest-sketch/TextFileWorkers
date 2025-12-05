
namespace TextFileGenerator.Utilities.IO
{
    /// <summary>
    /// Abstraction over filesystem paths and operations needed by generator phases.
    /// </summary>
    public interface IGeneratorFileSystemLayout
    {
        string OutputPath { get; }
        string TempDirectory { get; }

        void EnsureOutputDirectoryExists();
        void EnsureTempDirectoryExists();

        string CreatePartPath( int partIndex );
        string CreateTempFinalPath();
        void ReplaceFinal( string tempFinalPath );

        void TryRemoveTempDirectory();
        void TryDeleteFiles( IEnumerable<string> paths );
    }
}
