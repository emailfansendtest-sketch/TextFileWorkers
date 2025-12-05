using Common.IO.Writers.Interfaces;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Creates merge job runners used by merge-phase consumers.
    /// </summary>
    internal class SorterChunkMergeJobRunnerFactory : IJobRunnerFactory<MergeJob>
    {
        private readonly ISorterChunkMergePhaseSettings _settings;
        private readonly ISortedEntityCursorFactory _cursorFactory;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly ILoggerFactory _loggerFactory;

        public SorterChunkMergeJobRunnerFactory( ISorterChunkMergePhaseSettings settings,
            ISortedEntityCursorFactory cursorFactory,
            IOutputFileWriterFactory outputFileWriterFactory,
            ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _cursorFactory = cursorFactory;
            _outputFileWriterFactory = outputFileWriterFactory;
            _loggerFactory = loggerFactory;
        }

        public IJobRunner<MergeJob> Create()
            => new SorterChunkMergeJobRunner( _settings,
                _cursorFactory,
                _outputFileWriterFactory,
                _loggerFactory );
    }
}
