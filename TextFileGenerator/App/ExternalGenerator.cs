using Microsoft.Extensions.Logging;
using TextFileGenerator.CreatePartsPhase;
using TextFileGenerator.MergePartsPhase;
using TextFileGenerator.Utilities.IO;

namespace TextFileGenerator.App
{
    /// <summary>
    /// Orchestrates the generator end-to-end: creates part files (phase 1),
    /// concatenates them into a temporary final file (phase 2), then moves it to the output path.
    /// </summary>
    internal sealed class ExternalGenerator : IExternalGenerator
    {
        private readonly IPartGenerationPhaseRunner _phase1;
        private readonly IPartMergePhaseRunner _phase2;
        private readonly IGeneratorFileSystemLayout _workspace;
        private readonly ILogger<ExternalGenerator> _logger;

        public ExternalGenerator(
            IPartGenerationPhaseRunner phase1,
            IPartMergePhaseRunner phase2,
            IGeneratorFileSystemLayout workspace,
            ILogger<ExternalGenerator> logger )
        {
            _phase1 = phase1;
            _phase2 = phase2;
            _workspace = workspace;
            _logger = logger;
        }

        public async Task GenerateAsync( CancellationToken ct )
        {
            _workspace.EnsureOutputDirectoryExists();
            _workspace.EnsureTempDirectoryExists();

            _logger.LogInformation( "Phase 1: generating part files..." );
            var parts = ( await _phase1.RunAsync( ct ).ConfigureAwait( false ) ).ToList();

            if(parts.Count == 0)
            {
                _logger.LogWarning( "Nothing to generate (target size is zero). Writing empty output." );
                await File.WriteAllTextAsync( _workspace.OutputPath, string.Empty, ct ).ConfigureAwait( false );
                return;
            }

            _logger.LogInformation( "Phase 2: concatenating {Count} part files...", parts.Count );
            var tempFinal = await _phase2.RunAsync( parts, ct ).ConfigureAwait( false );

            _logger.LogInformation( "Finalizing output: {Output}", _workspace.OutputPath );
            _workspace.ReplaceFinal( tempFinal );

            _workspace.TryRemoveTempDirectory();
        }
    }
}
