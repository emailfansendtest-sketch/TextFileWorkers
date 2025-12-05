using Common.ParallelJobs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.MergeChunksPhase.Implementations;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.UnitTests.TestDoubles.FileSystem;
using TextFileSorter.UnitTests.TestDoubles.ParallelJobs;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter.UnitTests.MergeChunksPhase
{
    public class SorterChunkMergePhaseRunnerTests
    {
        [Fact]
        public async Task RunAsync_WhenRunsNullOrEmpty_Throws()
        {
            var sut = MakeSut( maxMergeDegree: 2,
                out _, out _, out _ );

            await Assert.ThrowsAsync<InvalidOperationException>( () => sut.RunAsync( null!, CancellationToken.None ) );
            await Assert.ThrowsAsync<InvalidOperationException>( () => sut.RunAsync( new List<string>(), CancellationToken.None ) );
        }

        [Fact]
        public async Task RunAsync_WhenSingleRun_ReturnsIt_AndDoesNotScheduleOrDeleteAnything()
        {
            var sut = MakeSut( maxMergeDegree: 2,
                out var queueFactory, out var schedulerFactory, out var layout );

            var input = new List<string> { "run1.txt" };

            var result = await sut.RunAsync( input, CancellationToken.None );

            Assert.Equal( "run1.txt", result );
            Assert.Equal( 0, queueFactory.CreateCount );
            Assert.Equal( 0, schedulerFactory.CreateCount );
            Assert.Empty( layout.DeletedBatches );
        }

        [Fact]
        public async Task RunAsync_TwoRuns_OnePass_EnqueuesOneJob_DeletesOriginalRuns_ReturnsFinalOutput()
        {
            // MaxMergeDegree >= 2 => one job for [r1,r2]
            var sut = MakeSut( maxMergeDegree: 10,
                out var queueFactory, out var schedulerFactory, out var layout );

            var queue = new CapturingJobQueue<MergeJob>();
            queueFactory.NextQueue = queue;

            var scheduler = new CapturingJobScheduler<MergeJob>();
            schedulerFactory.NextScheduler = scheduler;

            // scheduler returns exactly 1 output for the 1 job
            scheduler.JobResults = new[] { "merged.txt" };

            var input = new List<string> { "r1", "r2" };

            var result = await sut.RunAsync( input, CancellationToken.None );

            Assert.Equal( "merged.txt", result );

            // queue/scheduler lifecycle
            Assert.Equal( 1, queueFactory.CreateCount );
            Assert.Equal( 1, schedulerFactory.CreateCount );
            Assert.Equal( 1, scheduler.PerformSchedulingCount );
            Assert.True( queue.CompletedCalled );
            Assert.Equal( 1, scheduler.CompleteAsyncCount );

            // one job, input runs grouped correctly
            Assert.Single( queue.EnqueuedJobs );
            Assert.Equal( new[] { "r1", "r2" }, queue.EnqueuedJobs[ 0 ].InputRuns );

            // deletes previous runs batch
            Assert.Single( layout.DeletedBatches );
            Assert.Equal( new[] { "r1", "r2" }, layout.DeletedBatches[ 0 ] );
        }

        [Fact]
        public async Task RunAsync_FiveRuns_MaxDegree2_CreatesThreeJobsInPass1_ThenTwoJobsInPass2_ThenOneInPass3()
        {
            // Arrange
            var sut = MakeSut( maxMergeDegree: 2,
                out var queueFactory, out var schedulerFactory, out var layout );

            // We will run 3 passes:
            // Pass1: 5 runs -> 3 jobs -> outputs 3
            // Pass2: 3 runs -> 2 jobs -> outputs 2
            // Pass3: 2 runs -> 1 job -> outputs 1 (final)
            var schedulers = new Queue<CapturingJobScheduler<MergeJob>>( new[]
            {
                new CapturingJobScheduler<MergeJob> { JobResults = new[] { "p1a", "p1b", "p1c" } },
                new CapturingJobScheduler<MergeJob> { JobResults = new[] { "p2a", "p2b" } },
                new CapturingJobScheduler<MergeJob> { JobResults = new[] { "FINAL" } },
            } );

            var queues = new Queue<CapturingJobQueue<MergeJob>>( new[]
            {
                new CapturingJobQueue<MergeJob>(),
                new CapturingJobQueue<MergeJob>(),
                new CapturingJobQueue<MergeJob>(),
            } );

            queueFactory.QueueProvider = () => queues.Dequeue();
            schedulerFactory.SchedulerProvider = _ => schedulers.Dequeue();

            var input = new List<string> { "r1", "r2", "r3", "r4", "r5" };

            // Act
            var result = await sut.RunAsync( input, CancellationToken.None );

            // Assert final
            Assert.Equal( "FINAL", result );

            // Assert pass1 jobs: [r1,r2], [r3,r4], [r5]
            var q1 = queueFactory.CreatedQueues[ 0 ];
            Assert.Equal( 3, q1.EnqueuedJobs.Count );
            Assert.Equal( new[] { "r1", "r2" }, q1.EnqueuedJobs[ 0 ].InputRuns );
            Assert.Equal( new[] { "r3", "r4" }, q1.EnqueuedJobs[ 1 ].InputRuns );
            Assert.Equal( new[] { "r5" }, q1.EnqueuedJobs[ 2 ].InputRuns );

            // Assert pass2 jobs: [p1a,p1b], [p1c]
            var q2 = queueFactory.CreatedQueues[ 1 ];
            Assert.Equal( 2, q2.EnqueuedJobs.Count );
            Assert.Equal( new[] { "p1a", "p1b" }, q2.EnqueuedJobs[ 0 ].InputRuns );
            Assert.Equal( new[] { "p1c" }, q2.EnqueuedJobs[ 1 ].InputRuns );

            // Assert pass3 jobs: [p2a,p2b]
            var q3 = queueFactory.CreatedQueues[ 2 ];
            Assert.Single( q3.EnqueuedJobs );
            Assert.Equal( new[] { "p2a", "p2b" }, q3.EnqueuedJobs[ 0 ].InputRuns );

            // deletes happen per pass on the *previous* runs
            Assert.Equal( 3, layout.DeletedBatches.Count );
            Assert.Equal( new[] { "r1", "r2", "r3", "r4", "r5" }, layout.DeletedBatches[ 0 ] );
            Assert.Equal( new[] { "p1a", "p1b", "p1c" }, layout.DeletedBatches[ 1 ] );
            Assert.Equal( new[] { "p2a", "p2b" }, layout.DeletedBatches[ 2 ] );

            // scheduler lifecycle for each pass
            Assert.Equal( 3, schedulerFactory.CreateCount );
            Assert.All( queueFactory.CreatedQueues, q => Assert.True( q.CompletedCalled ) );
            Assert.All( schedulerFactory.CreatedSchedulers, s => Assert.Equal( 1, s.CompleteAsyncCount ) );
            Assert.All( schedulerFactory.CreatedSchedulers, s => Assert.Equal( 1, s.PerformSchedulingCount ) );
        }

        [Fact]
        public async Task RunAsync_WhenSchedulerReturnsWrongOutputCount_Throws_AndDoesNotDeleteCurrentRuns()
        {
            // Arrange
            var sut = MakeSut( maxMergeDegree: 2,
                out var queueFactory, out var schedulerFactory, out var layout );

            var queue = new CapturingJobQueue<MergeJob>();
            queueFactory.NextQueue = queue;

            var scheduler = new CapturingJobScheduler<MergeJob>
            {
                // For 3 runs @ degree 2 => pass creates 2 jobs but we return only 1 output -> should throw
                JobResults = new[] { "only-one" }
            };
            schedulerFactory.NextScheduler = scheduler;

            var input = new List<string> { "r1", "r2", "r3" };

            // Act + Assert
            await Assert.ThrowsAsync<InvalidOperationException>( () => sut.RunAsync( input, CancellationToken.None ) );

            // It should not delete runs if it couldn't validate pass outputs
            Assert.Empty( layout.DeletedBatches );

            // still completes queue/scheduler due to finally
            Assert.True( queue.CompletedCalled );
            Assert.Equal( 1, scheduler.CompleteAsyncCount );
        }

        // ------------------ helpers / fakes ------------------

        private static SorterChunkMergePhaseRunner MakeSut(
            int maxMergeDegree,
            out CapturingJobQueueFactory<MergeJob> queueFactory,
            out CapturingJobSchedulerFactory<MergeJob> schedulerFactory,
            out CapturingLayout layout )
        {
            var settings = new TestMergeSettings
            {
                MaxMergeDegree = maxMergeDegree,
                TempDirectory = "temp",
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) )
            };

            queueFactory = new CapturingJobQueueFactory<MergeJob>();
            schedulerFactory = new CapturingJobSchedulerFactory<MergeJob>();
            layout = new CapturingLayout();

            return new SorterChunkMergePhaseRunner( settings, queueFactory, schedulerFactory, layout );
        }

        private sealed class TestMergeSettings : ISorterChunkMergePhaseSettings
        {
            // IRuntimeSettings
            public int QueueCapacity { get; set; } = 128;
            public int DegreeOfParallelism { get; set; } = 1;
            public string TempDirectory { get; set; } = "";
            public int FileBufferChars { get; set; } = 8 * 1024;
            public Encoding Encoding { get; set; } = Encoding.UTF8;

            // ISorterChunkMergePhaseSettings
            public IComparer<MergeKey> Comparer { get; set; } = Comparer<MergeKey>.Default;
            public int MaxMergeDegree { get; set; }
        }
    }
}
