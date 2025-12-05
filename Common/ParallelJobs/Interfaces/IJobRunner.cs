namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Executes a specific job type and returns a string result (typically a produced file path).
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobRunner<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Executes the job synchronously within the consumer loop.
        /// </summary>
        /// <param name="job">Job instance to run.</param>
        /// <returns>A string result (e.g., output run file path).</returns>
        string Run(TJob job);
    }
}
