namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Factory for creating a fresh job queue instance (commonly one per phase pass).
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobQueueFactory<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Creates a new queue instance.
        /// </summary>
        IJobQueue<TJob> Create();
    }
}