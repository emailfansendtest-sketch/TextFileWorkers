using Common.IO.Writers.Interfaces;
using Common.Memory;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Processes a <see cref="ChunkJob"/> by sorting its records and writing them as a single sorted run file.
    /// Always relinquishes record text buffers back to the pool (subject to pool retention rules).
    /// </summary>
    internal class SorterCreateChunkFileJobRunner : IJobRunner<ChunkJob>
    {
        private readonly ISorterChunkCreationPhaseSettings _settings;
        private readonly IMemoryBufferPool _recordBufferPool;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly ILogger<SorterCreateChunkFileJobRunner> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SorterCreateChunkFileJobRunner"/> class.
        /// </summary>
        public SorterCreateChunkFileJobRunner( ISorterChunkCreationPhaseSettings settings,
            IMemoryBufferPool recordBufferPool,
            IOutputFileWriterFactory outputFileWriterFactory,
            ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _recordBufferPool = recordBufferPool;
            _outputFileWriterFactory = outputFileWriterFactory;
            _logger = loggerFactory.CreateLogger<SorterCreateChunkFileJobRunner>();
        }

        /// <summary>
        /// Sorts the input records and writes them to a new run file.
        /// </summary>
        /// <param name="job">The chunk job containing records to sort and write.</param>
        /// <returns>Path to the created run file.</returns>
        public string Run( ChunkJob job )
        {
            var records = job.Records;

            string runPath = Path.Combine( _settings.TempDirectory, $"run_{Guid.NewGuid():N}.txt" );

            _logger.LogDebug(
                "Run writer starting. Output={RunPath}, Records={RecordCount}.",
                runPath,
                records.Count );

            try
            {
                records.Sort( _settings.Comparer );

                using var writer = _outputFileWriterFactory.Create( runPath );

                _logger.LogInformation(
                    "Run created. Output={RunPath}, Records={RecordCount}.",
                    runPath,
                    records.Count );

                records.ForEach( r => writer.WriteLine ( r.Number, r.TextSpan ) );
            }
            catch(Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Run writer failed. Output={RunPath}, Records={RecordCount}.",
                    runPath,
                    records.Count );
                throw;
            }
            finally
            {
                // Always release the pooled char[] buffers
                foreach( var r in records )
                {
                    if( r.TextBuffer.Length <= _settings.MaxPooledTextChars )
                    {
                        _recordBufferPool.Relinquish( r.TextBuffer );
                    }
                    // else: drop on floor; let GC reclaim (often better for huge buffers)
                }
            }

            return runPath;
        }
    }
}
