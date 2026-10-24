using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.IO.Readers.Interfaces;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Orchestrates phase 1 (run creation): reads the input file sequentially, parses lines into <see cref="Record"/>
    /// instances, groups records into memory-bounded batches, and schedules jobs that sort/write each batch into a run file.
    /// </summary>
    /// <remarks>
    /// The phase is producer/consumer:
    /// - Producer (this runner) reads and batches records until the estimated memory budget is reached.
    /// - Consumers (scheduled by <see cref="IJobScheduler{TJob}"/>) process <see cref="ChunkJob"/> items to produce run files.
    ///
    /// The <see cref="ILineReader"/> returns pooled buffers; this runner ensures those buffers are relinquished promptly
    /// after records are created.
    /// </remarks>
    internal class SorterChunkCreationPhaseRunner : ISorterChunkCreationPhaseRunner
    {
        private readonly ISorterChunkCreationPhaseSettings _settings;
        private readonly IJobQueueFactory<ChunkJob> _jobQueueFactory;
        private readonly IJobSchedulerFactory<ChunkJob> _jobSchedulerFactory;
        private readonly ILineReaderFactory _lineReaderFactory;
        private readonly IRecordFactory _recordFactory;
        private readonly ILogger<SorterChunkCreationPhaseRunner> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SorterChunkCreationPhaseRunner"/> class.
        /// </summary>
        /// <param name="settings">Phase settings (input path, temp dir, memory budget, capacity hints).</param>
        /// <param name="jobQueueFactory">Factory used to create a bounded queue for chunk jobs.</param>
        /// <param name="jobSchedulerFactory">Factory used to create the scheduler that runs chunk jobs in parallel.</param>
        /// <param name="lineReaderFactory">Factory used to open a line reader for the configured input file.</param>
        /// <param name="recordFactory">Factory used to parse/convert raw lines into <see cref="Record"/> objects.</param>
        /// <param name="logger">Logger.</param>
        public SorterChunkCreationPhaseRunner( ISorterChunkCreationPhaseSettings settings,
            IJobQueueFactory<ChunkJob> jobQueueFactory,
			IJobSchedulerFactory<ChunkJob> jobSchedulerFactory,
            ILineReaderFactory lineReaderFactory,
            IRecordFactory recordFactory,
            ILogger<SorterChunkCreationPhaseRunner> logger ) 
        {
            _settings = settings;
			_jobQueueFactory = jobQueueFactory;
			_jobSchedulerFactory = jobSchedulerFactory;
            _lineReaderFactory = lineReaderFactory;
            _recordFactory = recordFactory;
            _logger = logger;
        }

        /// <summary>
        /// Executes the run creation phase and returns the file paths of the produced run files.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// A sequence of run file paths produced by chunk jobs. Each run is individually sorted according to the record comparer.
        /// </returns>
        public async Task<IEnumerable<string>> RunAsync( CancellationToken ct )
        {
            var jobQueue = _jobQueueFactory.Create();
            var jobScheduler = _jobSchedulerFactory.Create( jobQueue );

            _logger.LogInformation(
                "Run creation started. Input={InputPath}, TempDir={TempDir}, MemoryLimitBytes={Limit}, RecordCapacity={Cap}.",
                _settings.InputPath,
                _settings.TempDirectory,
                _settings.ProducerMemoryLimitBytes,
                _settings.RecordCapacity );

            var sw = Stopwatch.StartNew();

            jobScheduler.PerformScheduling( ct );

            try
            {
                await ProcessInputFileLinesAsync( jobQueue, ct );
            }
            finally
            {
                // Wait for any already-scheduled writers to finish before the external
                // sorter's finally block removes the per-run workspace.
                jobQueue.Complete();
                await jobScheduler.CompleteAsync().ConfigureAwait( false );
            }

            sw.Stop();

            var runs = jobScheduler.JobResults?.ToArray() ?? Array.Empty<string>();

            _logger.LogInformation(
                "Run creation finished. Runs={RunCount}, ElapsedMs={ElapsedMs}.",
                runs.Length,
                sw.ElapsedMilliseconds );

            return runs;
        }

        /// <summary>
        /// Reads input lines, converts them into records, and enqueues <see cref="ChunkJob"/> items once the estimated
        /// memory usage reaches the configured producer limit.
        /// </summary>
        /// <remarks>
        /// The produced jobs are consumed asynchronously by the job scheduler. This method also ensures that the pooled
        /// line buffers obtained from the line reader are relinquished promptly after record creation.
        /// </remarks>
        private async Task ProcessInputFileLinesAsync( IJobQueue<ChunkJob> jobQueue, CancellationToken ct )
        {
            long memoryLimitBytes = _settings.ProducerMemoryLimitBytes;
            long currentBytes = 0;

            long totalLines = 0;
            long totalJobs = 0;

            var records = new List<Record>( _settings.RecordCapacity );

            using var reader = _lineReaderFactory.Create( _settings.InputPath );

            while(reader.TryReadLine( out var line ))
            {
                totalLines++;

                var record = _recordFactory.Create( line! );
                records.Add( record );

                // Track on rented-size, not used-size: keeps memory estimate safer
                currentBytes += record.EstimatedBytes;

                // Important: relinquish the line buffer promptly (the record has its own pooled copy).
                line!.Relinquish();

                if(currentBytes >= memoryLimitBytes && records.Count > 0)
                {
                    var job = new ChunkJob { Records = records.ToList() };
                    await jobQueue.EnqueueAsync( job, ct );

                    _logger.LogDebug(
                        "Enqueued chunk job #{JobIndex}. Records={Count}, EstimatedBytes={Bytes}, TotalLines={TotalLines}.",
                        totalJobs,
                        job.Records.Count,
                        currentBytes,
                        totalLines );

                    records = new List<Record>( _settings.RecordCapacity );
                    currentBytes = 0;
                }
            }

            if(records.Count > 0)
            {
                totalJobs++;

                var job = new ChunkJob { Records = records };
                await jobQueue.EnqueueAsync( job, ct );

                _logger.LogDebug(
                    "Enqueued final chunk job #{JobIndex}. Records={Count}, TotalLines={TotalLines}.",
                    totalJobs,
                    job.Records.Count,
                    totalLines );
            }

            _logger.LogInformation(
                "Input processed. TotalLines={TotalLines}, ChunkJobs={ChunkJobs}.",
                totalLines,
                totalJobs );
        }
    }
}
