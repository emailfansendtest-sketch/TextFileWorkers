using Microsoft.Extensions.Logging;
using TextFileGenerator.Utilities.IO;

namespace TextFileGenerator.MergePartsPhase
{
    /// <summary>
    /// Implements phase 2 by streaming part files into a temporary final file.
    /// </summary>
    internal sealed class PartMergePhaseRunner : IPartMergePhaseRunner
    {
        private readonly IGeneratorFileSystemLayout _ws;
        private readonly IPartMergeSettings _settings;
        private readonly ILogger<PartMergePhaseRunner> _logger;

        public PartMergePhaseRunner( IGeneratorFileSystemLayout ws, IPartMergeSettings settings, ILogger<PartMergePhaseRunner> logger )
        {
            _ws = ws;
            _settings = settings;
            _logger = logger;
        }

        public async Task<string> RunAsync( List<string> parts, CancellationToken ct )
        {
            if(parts.Count == 0)
                throw new InvalidOperationException( "No parts to merge." );

            parts.Sort( StringComparer.Ordinal );

            string outPath = _ws.CreateTempFinalPath();

            await using var outStream = new FileStream(
                outPath, FileMode.Create, FileAccess.Write, FileShare.None,
                bufferSize: Math.Max( 4096, _settings.FileBufferChars ),
                options: FileOptions.SequentialScan );

            foreach(var p in parts)
            {
                ct.ThrowIfCancellationRequested();
                await using var inStream = new FileStream(
                    p, FileMode.Open, FileAccess.Read, FileShare.Read,
                    bufferSize: Math.Max( 4096, _settings.FileBufferChars ),
                    options: FileOptions.SequentialScan );

                await inStream.CopyToAsync( outStream, Math.Max( 4096, _settings.FileBufferChars ), ct ).ConfigureAwait( false );
            }

            await outStream.FlushAsync( ct ).ConfigureAwait( false );

            _logger.LogInformation( "Concatenation completed: {OutPath}", outPath );

            // optional, but keeps temp smaller during run
            _ws.TryDeleteFiles( parts );
            return outPath;
        }
    }
}
