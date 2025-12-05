namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Factory for creating a scheduler bound to a specific queue instance.
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobSchedulerFactory<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Creates a scheduler instance that will consume from the specified queue.
        /// </summary>
        IJobScheduler<TJob> Create( IJobQueue<TJob> jobQueue );
    }
}