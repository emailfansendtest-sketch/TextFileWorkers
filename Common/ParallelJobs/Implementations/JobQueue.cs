using Microsoft.Extensions.Logging;
using System.Threading.Channels;

using Common.ParallelJobs.Interfaces;

namespace Common.ParallelJobs.Implementations
{
    /// <summary>
    /// A bounded channel-based queue used to pass jobs from a single producer to one or more consumers.
    /// Provides backpressure by awaiting capacity when the queue is full.
    /// </summary>
    /// <typeparam name="TJob">The job type.</typeparam>
    /// <typeparam name="TSettings">Runtime settings type that provides queue capacity.</typeparam>
    public class JobQueue<TJob>: IJobQueue<TJob>
        where TJob : class, IJob
    {
        private readonly Channel<TJob> _channel;
        private readonly ILogger<JobQueue<TJob>> _logger;

        private long _enqueued;
        private int _completed;

        /// <summary>
        /// Initializes a new instance of the <see cref="JobQueue{TJob, TSettings}"/> class.
        /// </summary>
        /// <param name="settings">Runtime settings providing queue capacity.</param>
        /// <param name="logger">Logger instance.</param>
        public JobQueue( int queueCapacity, ILoggerFactory loggerFactory )
        {
            _logger = loggerFactory.CreateLogger<JobQueue<TJob>>();
            
            _channel = Channel.CreateBounded<TJob>(
                new BoundedChannelOptions( queueCapacity )
                {
                    FullMode = BoundedChannelFullMode.Wait,
                    SingleWriter = true,
                    SingleReader = false
                }
            );

            _logger.LogInformation(
                "JobQueue<{JobType}> created with capacity={Capacity}.",
                typeof( TJob ).Name,
                queueCapacity );
        }

        /// <summary>
        /// Enqueues a job asynchronously, waiting if the bounded queue is full.
        /// </summary>
        /// <param name="job">Job instance to enqueue.</param>
        /// <param name="ct">Cancellation token used to cancel backpressure waits.</param>
        public async ValueTask EnqueueAsync( TJob job, CancellationToken ct )
        {
            try
            {
                await _channel.Writer.WriteAsync( job, ct ).ConfigureAwait( false );
                var n = Interlocked.Increment( ref _enqueued );

                // Avoid noisy logs by default; bump to Trace if you want every enqueue.
                if(_logger.IsEnabled( LogLevel.Trace ))
                    _logger.LogTrace( "Enqueued {JobType} #{EnqueuedCount}.", typeof( TJob ).Name, n );
            }
            catch(OperationCanceledException) when(ct.IsCancellationRequested)
            {
                _logger.LogInformation( "Enqueue canceled for {JobType}.", typeof( TJob ).Name );
                throw;
            }
        }

        /// <summary>
        /// Enumerates jobs until the writer completes and the queue is drained.
        /// </summary>
        /// <param name="ct">Cancellation token used by consumers.</param>
        /// <returns>An async sequence of jobs.</returns>
        public IAsyncEnumerable<TJob> EnumerateJobsAsync( CancellationToken ct )
        {
            return _channel.Reader.ReadAllAsync( ct );
        }

        /// <summary>
        /// Marks the queue as complete, signaling that no more jobs will be enqueued.
        /// Consumers will continue draining until all items are processed.
        /// </summary>
        public void Complete()
        {
            if( Interlocked.Exchange( ref _completed, 1 ) != 0 )
                return;

            var ok = _channel.Writer.TryComplete();

            _logger.LogInformation(
                "JobQueue<{JobType}> completed (TryComplete={TryComplete}, enqueued={EnqueuedCount}).",
                typeof( TJob ).Name,
                ok,
                Volatile.Read( ref _enqueued ) );
        }
    }
}
