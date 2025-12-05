using global::TextFileSorter.Utilities.IO.Directories;
#nullable enable

namespace TextFileSorter.UnitTests.TestDoubles.FileSystem
{
    public sealed class CapturingLayout : ISorterFileSystemLayout
    {
        public CapturingLayout(
            string inputPath = "input.txt",
            string outputPath = "output.txt",
            string tempDirectory = "temp" )
        {
            InputPath = inputPath;
            OutputPath = outputPath;
            TempDirectory = tempDirectory;
        }

        // ---------- ISorterFileSystemLayout props ----------
        public string InputPath { get; }
        public string OutputPath { get; }
        public string TempDirectory { get; }

        // ---------- captured calls ----------
        public int EnsureOutputPathExistsCalls { get; private set; }
        public int EnsureTempDirectoryExistsCalls { get; private set; }
        public int RemoveTempDirectoryCalls { get; private set; }

        public List<string> AddedEmptyFiles { get; } = new();
        public List<(string Source, string Destination)> Replacements { get; } = new();

        /// <summary>
        /// Each call to DeleteFiles is recorded as a batch (preserving call boundaries).
        /// </summary>
        public List<List<string>> DeletedBatches { get; } = new();

        // ---------- ISorterFileSystemLayout methods ----------
        public void EnsureOutputPathExists() => EnsureOutputPathExistsCalls++;

        public void EnsureTempDirectoryExists() => EnsureTempDirectoryExistsCalls++;

        public void AddEmptyFile( string path )
        {
            if(path is null) throw new ArgumentNullException( nameof( path ) );
            AddedEmptyFiles.Add( path );
        }

        public void RemoveTempDirectory() => RemoveTempDirectoryCalls++;

        public void ReplaceFile( string source, string destination )
        {
            if(source is null) throw new ArgumentNullException( nameof( source ) );
            if(destination is null) throw new ArgumentNullException( nameof( destination ) );
            Replacements.Add( (source, destination) );
        }

        public void DeleteFiles( IEnumerable<string> paths )
        {
            if(paths is null) throw new ArgumentNullException( nameof( paths ) );
            DeletedBatches.Add( paths.ToList() );
        }
    }
}
