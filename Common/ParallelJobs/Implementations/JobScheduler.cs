using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

using Common.ParallelJobs.Interfaces;

namespace Common.ParallelJobs.Implementations
{
    /// <summary>
    /// Coordinates job processing by starting a fixed number of consumer tasks that drain a <see cref="IJobQueue{TJob}"/>,
    /// executing jobs via per-consumer <see cref="IJobRunner{TJob}"/> instances and collecting results.
    /// </summary>
    /// <typeparam name="TJob">The job type.</typeparam>
    public class JobScheduler<TJob> : IJobScheduler<TJob>
        where TJob : class, IJob
    {
        private readonly int _degreeOfParallelism;
        private readonly IJobQueue<TJob> _jobQueue;
        private readonly IJobRunnerFactory<TJob> _jobRunnerFactory;
        private readonly ILogger<JobScheduler<TJob>> _logger;

        private Task[]? _consumers;
        private ConcurrentBag<string>? _jobResults;

        /// <summary>
        /// Initializes a new instance of the <see cref="JobScheduler{TJob}"/> class.
        /// </summary>
        /// <param name="degreeOfParallelism">The maximum number of concurrent jobs.</param>
        /// <param name="jobQueue">Job queue to consume jobs from.</param>
        /// <param name="jobRunnerFactory">The job runner factory instance.</param>
        /// <param name="loggerFactory">Generic logger factory.</param>
        public JobScheduler( int degreeOfParallelism,
            IJobQueue<TJob> jobQueue,
            IJobRunnerFactory<TJob> jobRunnerFactory, 
            ILoggerFactory loggerFactory )
        {
            _degreeOfParallelism = degreeOfParallelism;
            _jobQueue = jobQueue;
            _jobRunnerFactory = jobRunnerFactory;
            _logger = loggerFactory.CreateLogger<JobScheduler<TJob>>();
        }

        /// <summary>
        /// Gets the results produced by job runners (materialized snapshot).
        /// Use after <see cref="CompleteAsync"/> completes.
        /// </summary>
        public IEnumerable<string>? JobResults => _jobResults?.ToArray();

        /// <summary>
        /// Starts consumer tasks that will run until the queue is completed and drained.
        /// Should only be called once; repeated calls are unsupported.
        /// </summary>
        /// <param name="ct">Cancellation token passed to consumer loops.</param>
        public void PerformScheduling( CancellationToken ct )
        {
            _jobResults = new ConcurrentBag<string>();

            _logger.LogInformation(
                "Starting JobScheduler<{JobType}> with dop={Dop}.",
                nameof( TJob ),
                _degreeOfParallelism );

            _consumers = Enumerable.Range( 0, _degreeOfParallelism ).Select(
                workerId => Task.Run( 
                    async() => await ScheduleRunner( workerId, ct ), ct )
            ).ToArray();
        }

        /// <summary>
        /// Worker routine that creates one runner instance and processes jobs from the queue sequentially.
        /// </summary>
        private async Task ScheduleRunner( int workerId, CancellationToken ct )
        {
            var runner = _jobRunnerFactory.Create();
            long processed = 0;

            using var scope = _logger.BeginScope( new Dictionary<string, object>
            {
                [ "JobType" ] = typeof( TJob ).Name,
                [ "WorkerId" ] = workerId
            } );

            _logger.LogDebug( "Worker started." );

            try
            {
                await foreach( var job in _jobQueue.EnumerateJobsAsync( ct ) )
                {
                    processed++;

                    string result;
                    try
                    {
                        result = runner.Run( job );
                    }
                    catch(Exception ex)
                    {
                        _logger.LogError( ex, "Job runner failed on job #{JobIndex}.", processed );
                        throw;
                    }

                    _jobResults!.Add( result );

                    if(_logger.IsEnabled( LogLevel.Trace ))
                    {
                        _logger.LogTrace( "Job #{JobIndex} produced result: {Result}.", processed, result );
                    }
                }
            }
            catch(OperationCanceledException) when( ct.IsCancellationRequested )
            {
                _logger.LogInformation( "Worker canceled after processing {Processed}.", processed );
                throw;
            }
            finally
            {
                _logger.LogDebug( "Worker stopped. Processed={Processed}.", processed );
            }
        }

        /// <summary>
        /// Waits for all consumers to finish. This typically requires the producer to call <see cref="IJobQueue{TJob}.Complete"/>.
        /// </summary>
        public async Task CompleteAsync()
        {
            if(_consumers == null)
            {
                throw new InvalidOperationException( 
                    $"Attempt to complete scheduling for {typeof( TJob ).Name} without starting it." );
            }

            _logger.LogInformation( 
                "Waiting for JobScheduler<{JobType}> consumers to finish...", 
                typeof( TJob ).Name );

            await Task.WhenAll( _consumers ).ConfigureAwait( false );

            var resultsCount = _jobResults?.Count ?? 0;
            _logger.LogInformation( 
                "JobScheduler<{JobType}> finished. Results={ResultsCount}.", 
                typeof( TJob ).Name, 
                resultsCount );

            _consumers = null;
        }
    }
}
