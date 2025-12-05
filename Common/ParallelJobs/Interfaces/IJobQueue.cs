namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Producer-consumer queue abstraction for jobs (typically backed by a bounded channel).
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobQueue<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Enqueues a job asynchronously. May await if the queue is full (backpressure).
        /// </summary>
        ValueTask EnqueueAsync( TJob job, CancellationToken ct );

        /// <summary>
        /// Enumerates jobs until the producer completes and the queue is drained.
        /// </summary>
        IAsyncEnumerable<TJob> EnumerateJobsAsync( CancellationToken ct );

        /// <summary>
        /// Signals that no more jobs will be enqueued.
        /// </summary>
        void Complete();
    }
}