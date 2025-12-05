using Microsoft.Extensions.Logging;

using Common.IO.Writers.Interfaces;
using Common.Memory;
using Common.ParallelJobs.Interfaces;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Creates <see cref="IJobRunner{TJob}"/> instances for <see cref="ChunkJob"/> processing.
    /// Runners are created per consumer to avoid sharing non-thread-safe state.
    /// </summary>
    internal class SorterChunkCreationJobRunnerFactory : IJobRunnerFactory<ChunkJob>
    {
        private readonly ISorterChunkCreationPhaseSettings _settings;
        private readonly IMemoryBufferPool _recordBufferPool;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly ILoggerFactory _loggerFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SorterChunkCreationJobRunnerFactory"/> class.
        /// </summary>
        public SorterChunkCreationJobRunnerFactory( ISorterChunkCreationPhaseSettings settings,
            IMemoryBufferPool recordBufferPool,
            IOutputFileWriterFactory outputFileWriterFactory,
            ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _recordBufferPool = recordBufferPool;
            _outputFileWriterFactory = outputFileWriterFactory;
            _loggerFactory = loggerFactory;
        }

        /// <summary>
        /// Creates a new runner instance used by a consumer to process chunk jobs.
        /// </summary>
        public IJobRunner<ChunkJob> Create()
            => new SorterCreateChunkFileJobRunner( _settings, 
                _recordBufferPool, 
                _outputFileWriterFactory,
                _loggerFactory );
    }
}
