namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Factory for creating job runner instances (often one per worker).
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobRunnerFactory<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Creates a new runner instance for processing jobs.
        /// </summary>
        IJobRunner<TJob> Create();
    }
}