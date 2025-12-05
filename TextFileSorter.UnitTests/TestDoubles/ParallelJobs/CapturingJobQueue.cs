#nullable enable
using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.ParallelJobs
{
    public sealed class CapturingJobQueue<TJob> : IJobQueue<TJob>
        where TJob : class, IJob
    {
        public List<TJob> EnqueuedJobs { get; } = new();
        public bool CompletedCalled { get; private set; }

        public ValueTask EnqueueAsync( TJob job, CancellationToken ct )
        {
            EnqueuedJobs.Add( job );
            return ValueTask.CompletedTask;
        }

        public IAsyncEnumerable<TJob> EnumerateJobsAsync( CancellationToken ct )
            => throw new NotSupportedException( "Not needed for these unit tests." );

        public void Complete() => CompletedCalled = true;
    }
}
