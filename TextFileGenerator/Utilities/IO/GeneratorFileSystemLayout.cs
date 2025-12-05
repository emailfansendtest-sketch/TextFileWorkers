using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TextFileGenerator.Options;

namespace TextFileGenerator.Utilities.IO
{
    /// <summary>
    /// Defines output and temporary filesystem layout for an execution and provides common file operations.
    /// </summary>
    internal sealed class GeneratorFileSystemLayout : IGeneratorFileSystemLayout
    {
        private readonly ILogger<GeneratorFileSystemLayout> _logger;

        public GeneratorFileSystemLayout( IOptions<GeneratorOptions> options, ILogger<GeneratorFileSystemLayout> logger )
        {
            _logger = logger;

            OutputPath = Path.GetFullPath( options.Value.OutputPath );
            TempDirectory = Path.Combine( options.Value.TempBaseDirectory, $"gen_{Guid.NewGuid():N}" );
        }

        public string OutputPath { get; }
        public string TempDirectory { get; }

        public void EnsureOutputDirectoryExists()
        {
            var dir = Path.GetDirectoryName( Path.GetFullPath( OutputPath ) ) ?? ".";
            Directory.CreateDirectory( dir );
        }

        public void EnsureTempDirectoryExists() => Directory.CreateDirectory( TempDirectory );

        public string CreatePartPath( int partIndex )
            => Path.Combine( TempDirectory, $"part_{partIndex:D4}_{Guid.NewGuid():N}.txt" );

        public string CreateTempFinalPath()
            => Path.Combine( TempDirectory, $"final_{Guid.NewGuid():N}.txt" );

        public void ReplaceFinal( string tempFinalPath )
        {
            if(File.Exists( OutputPath ))
            {
                try { File.Delete( OutputPath ); }
                catch(Exception ex) { _logger.LogWarning( ex, "Failed to delete existing output: {Path}", OutputPath ); }
            }

            File.Move( tempFinalPath, OutputPath );
        }

        public void TryRemoveTempDirectory()
        {
            if(!Directory.Exists( TempDirectory )) return;
            try { Directory.Delete( TempDirectory, true ); }
            catch(Exception ex) { _logger.LogWarning( ex, "Failed to delete temp directory: {Dir}", TempDirectory ); }
        }

        public void TryDeleteFiles( IEnumerable<string> paths )
        {
            foreach(var p in paths)
            {
                try { File.Delete( p ); }
                catch(Exception ex) { _logger.LogDebug( ex, "Failed to delete file: {File}", p ); }
            }
        }
    }
}
