using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.ParallelJobs
{
    sealed class CapturingJobQueueFactory<TJob> : IJobQueueFactory<TJob>
            where TJob : class, IJob
    {
        public int CreateCount { get; private set; }

        public CapturingJobQueue<TJob>? NextQueue { get; set; }

        public Func<CapturingJobQueue<TJob>>? QueueProvider { get; set; }

        public List<CapturingJobQueue<TJob>> CreatedQueues { get; } = new();

        public IJobQueue<TJob> Create()
        {
            CreateCount++;

            CapturingJobQueue<TJob> q =
                QueueProvider != null ? QueueProvider() :
                NextQueue ?? new CapturingJobQueue<TJob>();

            CreatedQueues.Add( q );
            return q;
        }
    }
}
