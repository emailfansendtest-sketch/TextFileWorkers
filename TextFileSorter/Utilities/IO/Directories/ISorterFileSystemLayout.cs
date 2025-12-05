
namespace TextFileSorter.Utilities.IO.Directories
{
    /// <summary>
    /// Abstraction over file and directory layout used by the sorter.
    /// Responsible for locating input/output paths and managing the temp workspace.
    /// </summary>
    public interface ISorterFileSystemLayout
    {
        /// <summary>Gets the full path to the input file.</summary>
        string InputPath { get; }

        /// <summary>Gets the full path to the final output file.</summary>
        string OutputPath { get; }

        /// <summary>Gets the directory where intermediate run files live.</summary>
        string TempDirectory { get; }

        /// <summary>Ensures the directory containing the output file exists.</summary>
        void EnsureOutputPathExists();

        /// <summary>Ensures the temporary workspace directory exists.</summary>
        void EnsureTempDirectoryExists();

        /// <summary>Creates an empty file at the specified path.</summary>
        void AddEmptyFile(string path);

        /// <summary>Deletes the temporary workspace directory (best effort).</summary>
        void RemoveTempDirectory();

        /// <summary>Replaces the destination file with the source file.</summary>
        void ReplaceFile( string source, string destination );

        /// <summary>Deletes the specified files (best effort).</summary>
        void DeleteFiles( IEnumerable<string> paths );
    }
}
