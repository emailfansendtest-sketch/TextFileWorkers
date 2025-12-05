namespace Common.ParallelJobs.Interfaces
{
    /// <summary>
    /// Coordinates worker tasks that consume from a job queue and execute jobs using runners.
    /// Collects string results (typically produced artifact paths).
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    public interface IJobScheduler<TJob>
        where TJob : class, IJob
    {
        /// <summary>
        /// Starts worker tasks that will drain the queue until completion.
        /// </summary>
        void PerformScheduling( CancellationToken ct );

        /// <summary>
        /// Awaits completion of all workers (requires queue completion).
        /// </summary>
        Task CompleteAsync();

        /// <summary>
        /// Results produced by job runners (e.g. intermediate output run paths).
        /// </summary>
        public IEnumerable<string>? JobResults { get; }
    }
}