
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TextFileSorter.Utilities.IO.Directories
{
    /// <summary>
    /// Provides input/output/temporary paths for the sorter and encapsulates
    /// directory and file operations used by the pipeline.
    /// </summary>
    internal class SorterFileSystemLayout : ISorterFileSystemLayout
    {
        private readonly ILogger<SorterFileSystemLayout> _logger;
        private bool _workspaceCreated;

        public SorterFileSystemLayout( ILogger<SorterFileSystemLayout> logger, IOptions<SorterOptions> options )
        {
            _logger = logger;

            var opt = options.Value;

            InputPath = opt.InputPath;

            OutputPath = opt.OutputPath;

            // The configured directory is a BASE directory. Never delete it: each sorter
            // instance owns only its uniquely named child workspace.
            TempDirectory = Path.Combine(
                Path.GetFullPath( opt.TempDirectory ),
                $"sort_{Guid.NewGuid():N}" );
        }

        public string InputPath { get; }

        public string OutputPath { get; }

        public string TempDirectory { get; }

        public void EnsureOutputPathExists()
        {
            var outputDirectory = Path.GetDirectoryName( Path.GetFullPath( OutputPath ) ) ?? ".";
            Directory.CreateDirectory( outputDirectory );
        }
        public void EnsureTempDirectoryExists()
        {
            Directory.CreateDirectory( TempDirectory );
            _workspaceCreated = true;
        }

        public void RemoveTempDirectory()
        {
            // Only an actual workspace created by this instance may be deleted.
            // In particular, the user-supplied temp base is never removed.
            if( !_workspaceCreated )
            {
                return;
            }

            try
            {
                if( Directory.Exists( TempDirectory ) )
                {
                    Directory.Delete( TempDirectory, recursive: true );
                }
                _workspaceCreated = false;
            }
            catch(Exception ex)
            {
                _logger.LogWarning( ex, "Could not clean up sorting workspace {Path}.", TempDirectory );
            }
        }

        public void AddEmptyFile( string path )
        {
            File.WriteAllText( path, string.Empty );
        }

        public void ReplaceFile( string source, string destination )
        {
            if(Path.GetFullPath( source )
                .Equals( Path.GetFullPath( destination ), StringComparison.OrdinalIgnoreCase ))
            {
                return;
            }

            if( File.Exists( destination ) )
            {
                TryDeleteFile( destination );
            }

            File.Move( source, destination );
        }

        public void DeleteFiles( IEnumerable<string> paths )
        {
            foreach( var path in paths )
            {
                TryDeleteFile( path );
            }
        }

        private void TryDeleteFile( string path )
        {
            try
            {
                File.Delete( path );
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "File delete attempt failed. Path={Path}.", path );
            }
        }
    }
}
