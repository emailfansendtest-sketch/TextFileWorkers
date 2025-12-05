#nullable enable
using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.ParallelJobs
{
    public sealed class CapturingJobScheduler<TJob> : IJobScheduler<TJob>
        where TJob : class, IJob
    {
        public IEnumerable<string>? JobResults { get; set; }

        public int PerformSchedulingCount { get; private set; }
        public int CompleteAsyncCount { get; private set; }

        public void PerformScheduling( CancellationToken ct ) => PerformSchedulingCount++;

        public Task CompleteAsync()
        {
            CompleteAsyncCount++;
            return Task.CompletedTask;
        }
    }
}
