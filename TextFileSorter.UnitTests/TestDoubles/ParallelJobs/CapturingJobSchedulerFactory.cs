using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.ParallelJobs
{
    internal sealed class CapturingJobSchedulerFactory<TJob> : IJobSchedulerFactory<TJob>
            where TJob : class, IJob
    {
        public int CreateCount { get; private set; }

        public CapturingJobScheduler<TJob>? NextScheduler { get; set; }

        public Func<IJobQueue<TJob>, CapturingJobScheduler<TJob>>? SchedulerProvider { get; set; }

        public List<CapturingJobScheduler<TJob>> CreatedSchedulers { get; } = new();

        public IJobScheduler<TJob> Create( IJobQueue<TJob> jobQueue )
        {
            CreateCount++;

            CapturingJobScheduler<TJob> s =
                SchedulerProvider != null ? SchedulerProvider( jobQueue ) :
                NextScheduler ?? new CapturingJobScheduler<TJob>();

            CreatedSchedulers.Add( s );
            return s;
        }
    }
}
