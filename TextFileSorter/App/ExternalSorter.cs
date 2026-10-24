using Microsoft.Extensions.Logging;
using TextFileSorter.App;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter
{
    /// <summary>
    /// Default implementation of <see cref="IExternalSorter"/> that wires together
    /// the chunk-creation phase, the merge phase, and the filesystem layout.
    /// </summary>
    internal sealed class ExternalSorter : IExternalSorter
    {
        private readonly ISorterChunkCreationPhaseRunner _createRuns;
        private readonly ISorterChunkMergePhaseRunner _mergeRuns;
        private readonly ISorterFileSystemLayout _fileSystemLayout;
        private readonly ILogger<ExternalSorter> _logger;

        public ExternalSorter(
            ISorterChunkCreationPhaseRunner createRuns,
            ISorterChunkMergePhaseRunner mergeRuns,
            ISorterFileSystemLayout fileSystemLayout,
            ILogger<ExternalSorter> logger )
        {
            _createRuns = createRuns;
            _mergeRuns = mergeRuns;
            _fileSystemLayout = fileSystemLayout;
            _logger = logger;
        }
        
        public async Task SortAsync( CancellationToken ct )
        {
            _fileSystemLayout.EnsureOutputPathExists();

            try
            {
                _fileSystemLayout.EnsureTempDirectoryExists();

                _logger.LogInformation( "Phase 1: creating initial runs from {Input}", _fileSystemLayout.InputPath );
                var runs = new List<string>( await _createRuns.RunAsync( ct ).ConfigureAwait( false ) );

                if( runs.Count == 0 )
                {
                    _logger.LogWarning( "No runs created (empty input?). Writing empty output." );
                    await File.WriteAllTextAsync( _fileSystemLayout.OutputPath, string.Empty, ct ).ConfigureAwait( false );
                    return;
                }

                _logger.LogInformation( "Phase 2: merging {RunCount} runs", runs.Count );
                var finalRunPath = await _mergeRuns.RunAsync( runs, ct ).ConfigureAwait( false );

                _logger.LogInformation( "Finalizing output: {Output}", _fileSystemLayout.OutputPath );
                _fileSystemLayout.ReplaceFile( finalRunPath, _fileSystemLayout.OutputPath );
            }
            finally
            {
                // Cleanup succeeds, fails, empty input, or cancellation: the layout
                // removes only this run's isolated workspace (best effort).
                _fileSystemLayout.RemoveTempDirectory();
            }
        }
    }
}
