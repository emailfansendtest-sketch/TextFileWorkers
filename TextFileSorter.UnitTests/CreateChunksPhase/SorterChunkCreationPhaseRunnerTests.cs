using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.CreateChunksPhase.Implementations;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.UnitTests.TestDoubles.LineBuffers;
using TextFileSorter.UnitTests.TestDoubles.ParallelJobs;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using Record = TextFileSorter.CreateChunksPhase.Models.Record;

namespace TextFileSorter.UnitTests.CreateChunksPhase
{
    public class SorterChunkCreationPhaseRunnerTests
    {
        [Fact]
        public async Task RunAsync_WhenInputUnderMemoryLimit_EnqueuesSingleJobWithAllRecords_AndReturnsSchedulerResults()
        {
            // Arrange
            var lines = new[] { "1. apple", "2. banana" };
            var lineBuffers = lines.Select( s => new TestLineBuffer( s ) ).ToList();
            var reader = new FakeLineReader( lineBuffers );

            var settings = new TestSettings
            {
                InputPath = "input.txt",
                TempDirectory = "temp",
                ProducerMemoryLimitBytes = 10_000,  // high enough => single final job
                RecordCapacity = 16
            };

            var recordFactory = new Mock<IRecordFactory>( MockBehavior.Strict );
            recordFactory
                .Setup( r => r.Create( It.IsAny<ILineBuffer>() ) )
                .Returns( MakeRecord( rentedChars: 10 ) ); // EstimatedBytes = 10*2 + 32 = 52

            var lineReaderFactory = new Mock<ILineReaderFactory>( MockBehavior.Strict );
            lineReaderFactory
                .Setup( f => f.Create( settings.InputPath ) )
                .Returns( reader );

            var queue = new CapturingJobQueue<ChunkJob>();

            var jobQueueFactory = new Mock<IJobQueueFactory<ChunkJob>>( MockBehavior.Strict );
            jobQueueFactory.Setup( f => f.Create() ).Returns( queue );

            var schedulerResults = new[] { "runA.tmp", "runB.tmp" };

            var scheduler = new Mock<IJobScheduler<ChunkJob>>( MockBehavior.Strict );
            scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
            scheduler.Setup( s => s.CompleteAsync() ).Returns( Task.CompletedTask );
            scheduler.SetupGet( s => s.JobResults ).Returns( schedulerResults );

            var jobSchedulerFactory = new Mock<IJobSchedulerFactory<ChunkJob>>( MockBehavior.Strict );
            jobSchedulerFactory.Setup( f => f.Create( queue ) ).Returns( scheduler.Object );

            var sut = new SorterChunkCreationPhaseRunner(
                settings,
                jobQueueFactory.Object,
                jobSchedulerFactory.Object,
                lineReaderFactory.Object,
                recordFactory.Object,
                NullLogger<SorterChunkCreationPhaseRunner>.Instance );

            // Act
            var runs = ( await sut.RunAsync( CancellationToken.None ) ).ToArray();

            // Assert - scheduling / lifecycle
            jobQueueFactory.Verify( f => f.Create(), Times.Once );
            jobSchedulerFactory.Verify( f => f.Create( queue ), Times.Once );
            scheduler.Verify( s => s.PerformScheduling( It.IsAny<CancellationToken>() ), Times.Once );
            scheduler.Verify( s => s.CompleteAsync(), Times.Once );

            Assert.True( queue.CompletedCalled );

            // Assert - output
            Assert.Equal( schedulerResults, runs );

            // Assert - jobs
            Assert.Single( queue.EnqueuedJobs );
            Assert.Equal( 2, queue.EnqueuedJobs[ 0 ].Records.Count );

            // Assert - relinquish is called for each produced line
            Assert.All( lineBuffers, lb => Assert.True( lb.WasRelinquished ) );

            // Assert - reader disposed
            Assert.True( reader.WasDisposed );

            recordFactory.Verify( r => r.Create( It.IsAny<ILineBuffer>() ), Times.Exactly( lines.Length ) );
        }

        [Fact]
        public async Task RunAsync_WhenMemoryLimitReached_FlushesMultipleChunkJobs()
        {
            // Arrange
            // each record EstimatedBytes = 52, memory limit 100 => flush after 2 records, then final 1 record
            var lines = new[] { "1. a", "2. b", "3. c" };
            var lineBuffers = lines.Select( s => new TestLineBuffer( s ) ).ToList();
            var reader = new FakeLineReader( lineBuffers );

            var settings = new TestSettings
            {
                InputPath = "input.txt",
                TempDirectory = "temp",
                ProducerMemoryLimitBytes = 100,
                RecordCapacity = 16
            };

            var recordFactory = new Mock<IRecordFactory>( MockBehavior.Strict );
            recordFactory
                .Setup( r => r.Create( It.IsAny<ILineBuffer>() ) )
                .Returns( MakeRecord( rentedChars: 10 ) ); // 52 bytes each

            var lineReaderFactory = new Mock<ILineReaderFactory>( MockBehavior.Strict );
            lineReaderFactory.Setup( f => f.Create( settings.InputPath ) ).Returns( reader );

            var queue = new CapturingJobQueue<ChunkJob>();

            var jobQueueFactory = new Mock<IJobQueueFactory<ChunkJob>>( MockBehavior.Strict );
            jobQueueFactory.Setup( f => f.Create() ).Returns( queue );

            var scheduler = new Mock<IJobScheduler<ChunkJob>>( MockBehavior.Strict );
            scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
            scheduler.Setup( s => s.CompleteAsync() ).Returns( Task.CompletedTask );
            scheduler.SetupGet( s => s.JobResults ).Returns( Array.Empty<string>() );

            var jobSchedulerFactory = new Mock<IJobSchedulerFactory<ChunkJob>>( MockBehavior.Strict );
            jobSchedulerFactory.Setup( f => f.Create( queue ) ).Returns( scheduler.Object );

            var sut = new SorterChunkCreationPhaseRunner(
                settings,
                jobQueueFactory.Object,
                jobSchedulerFactory.Object,
                lineReaderFactory.Object,
                recordFactory.Object,
                NullLogger<SorterChunkCreationPhaseRunner>.Instance );

            // Act
            await sut.RunAsync( CancellationToken.None );

            // Assert
            Assert.Equal( 2, queue.EnqueuedJobs.Count );
            Assert.Equal( 2, queue.EnqueuedJobs[ 0 ].Records.Count );
            Assert.Single( queue.EnqueuedJobs[ 1 ].Records);

            Assert.All( lineBuffers, lb => Assert.True( lb.WasRelinquished ) );
            Assert.True( queue.CompletedCalled );

            recordFactory.Verify( r => r.Create( It.IsAny<ILineBuffer>() ), Times.Exactly( lines.Length ) );
        }

        [Fact]
        public async Task RunAsync_WhenMemoryLimitEqualsSingleRecordSize_FlushesEachRecord_AndNoFinalJob()
        {
            // Arrange
            // each record EstimatedBytes = 52, memory limit 52 => flush each time, leaving no final records
            var lines = new[] { "1. a", "2. b", "3. c" };
            var lineBuffers = lines.Select( s => new TestLineBuffer( s ) ).ToList();
            var reader = new FakeLineReader( lineBuffers );

            var settings = new TestSettings
            {
                InputPath = "input.txt",
                TempDirectory = "temp",
                ProducerMemoryLimitBytes = 52,
                RecordCapacity = 16
            };

            var recordFactory = new Mock<IRecordFactory>( MockBehavior.Strict );
            recordFactory
                .Setup( r => r.Create( It.IsAny<ILineBuffer>() ) )
                .Returns( MakeRecord( rentedChars: 10 ) ); // 52 bytes

            var lineReaderFactory = new Mock<ILineReaderFactory>( MockBehavior.Strict );
            lineReaderFactory.Setup( f => f.Create( settings.InputPath ) ).Returns( reader );

            var queue = new CapturingJobQueue<ChunkJob>();
            var jobQueueFactory = new Mock<IJobQueueFactory<ChunkJob>>( MockBehavior.Strict );
            jobQueueFactory.Setup( f => f.Create() ).Returns( queue );

            var scheduler = new Mock<IJobScheduler<ChunkJob>>( MockBehavior.Strict );
            scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
            scheduler.Setup( s => s.CompleteAsync() ).Returns( Task.CompletedTask );
            scheduler.SetupGet( s => s.JobResults ).Returns( Array.Empty<string>() );

            var jobSchedulerFactory = new Mock<IJobSchedulerFactory<ChunkJob>>( MockBehavior.Strict );
            jobSchedulerFactory.Setup( f => f.Create( queue ) ).Returns( scheduler.Object );

            var sut = new SorterChunkCreationPhaseRunner(
                settings,
                jobQueueFactory.Object,
                jobSchedulerFactory.Object,
                lineReaderFactory.Object,
                recordFactory.Object,
                NullLogger<SorterChunkCreationPhaseRunner>.Instance );

            // Act
            await sut.RunAsync( CancellationToken.None );

            // Assert
            Assert.Equal( 3, queue.EnqueuedJobs.Count );
            Assert.All( queue.EnqueuedJobs, j => Assert.Single( j.Records) );
            Assert.True( queue.CompletedCalled );

            Assert.All( lineBuffers, lb => Assert.True( lb.WasRelinquished ) );
        }

        [Fact]
        public async Task RunAsync_WhenInputEmpty_EnqueuesNoJobs()
        {
            // Arrange
            var reader = new FakeLineReader( new List<TestLineBuffer>() );

            var settings = new TestSettings
            {
                InputPath = "input.txt",
                TempDirectory = "temp",
                ProducerMemoryLimitBytes = 100,
                RecordCapacity = 16
            };

            var recordFactory = new Mock<IRecordFactory>( MockBehavior.Strict );

            var lineReaderFactory = new Mock<ILineReaderFactory>( MockBehavior.Strict );
            lineReaderFactory.Setup( f => f.Create( settings.InputPath ) ).Returns( reader );

            var queue = new CapturingJobQueue<ChunkJob>();
            var jobQueueFactory = new Mock<IJobQueueFactory<ChunkJob>>( MockBehavior.Strict );
            jobQueueFactory.Setup( f => f.Create() ).Returns( queue );

            var scheduler = new Mock<IJobScheduler<ChunkJob>>( MockBehavior.Strict );
            scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
            scheduler.Setup( s => s.CompleteAsync() ).Returns( Task.CompletedTask );
            scheduler.SetupGet( s => s.JobResults ).Returns( Array.Empty<string>() );

            var jobSchedulerFactory = new Mock<IJobSchedulerFactory<ChunkJob>>( MockBehavior.Strict );
            jobSchedulerFactory.Setup( f => f.Create( queue ) ).Returns( scheduler.Object );

            var sut = new SorterChunkCreationPhaseRunner(
                settings,
                jobQueueFactory.Object,
                jobSchedulerFactory.Object,
                lineReaderFactory.Object,
                recordFactory.Object,
                NullLogger<SorterChunkCreationPhaseRunner>.Instance );

            // Act
            await sut.RunAsync( CancellationToken.None );

            // Assert
            Assert.Empty( queue.EnqueuedJobs );
            Assert.True( queue.CompletedCalled );
            Assert.True( reader.WasDisposed );

            recordFactory.Verify( r => r.Create( It.IsAny<ILineBuffer>() ), Times.Never );
        }

        [Fact]
        public async Task RunAsync_WhenRecordFactoryThrows_StillCompletesQueue_AndDoesNotAwaitSchedulerCompletion()
        {
            // Arrange
            var line1 = new TestLineBuffer( "1. ok" );
            var line2 = new TestLineBuffer( "2. boom" );
            var reader = new FakeLineReader( new List<TestLineBuffer> { line1, line2 } );

            var settings = new TestSettings
            {
                InputPath = "input.txt",
                TempDirectory = "temp",
                ProducerMemoryLimitBytes = 10_000,
                RecordCapacity = 16
            };

            var recordFactory = new Mock<IRecordFactory>( MockBehavior.Strict );
            recordFactory
                .SetupSequence( r => r.Create( It.IsAny<ILineBuffer>() ) )
                .Returns( MakeRecord( rentedChars: 10 ) )
                .Throws( new InvalidOperationException( "boom" ) );

            var lineReaderFactory = new Mock<ILineReaderFactory>( MockBehavior.Strict );
            lineReaderFactory.Setup( f => f.Create( settings.InputPath ) ).Returns( reader );

            var queue = new CapturingJobQueue<ChunkJob>();
            var jobQueueFactory = new Mock<IJobQueueFactory<ChunkJob>>( MockBehavior.Strict );
            jobQueueFactory.Setup( f => f.Create() ).Returns( queue );

            var scheduler = new Mock<IJobScheduler<ChunkJob>>( MockBehavior.Strict );
            scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
            // NOTE: we do NOT setup CompleteAsync; it should not be called because exception propagates.
            scheduler.SetupGet( s => s.JobResults ).Returns( Array.Empty<string>() );

            var jobSchedulerFactory = new Mock<IJobSchedulerFactory<ChunkJob>>( MockBehavior.Strict );
            jobSchedulerFactory.Setup( f => f.Create( queue ) ).Returns( scheduler.Object );

            var sut = new SorterChunkCreationPhaseRunner(
                settings,
                jobQueueFactory.Object,
                jobSchedulerFactory.Object,
                lineReaderFactory.Object,
                recordFactory.Object,
                NullLogger<SorterChunkCreationPhaseRunner>.Instance );

            // Act + Assert
            await Assert.ThrowsAsync<InvalidOperationException>( () => sut.RunAsync( CancellationToken.None ) );

            // Queue is still completed due to finally{} in RunAsync
            Assert.True( queue.CompletedCalled );

            // First line relinquished (Create succeeded), second not (Create threw before Relinquish())
            Assert.True( line1.WasRelinquished );
            Assert.False( line2.WasRelinquished );

            // Scheduler completion should NOT be awaited after exception (current implementation)
            scheduler.Verify( s => s.CompleteAsync(), Times.Never );

            Assert.True( reader.WasDisposed );
        }

        // -------- helpers --------

        private static Record MakeRecord( int rentedChars )
            => new Record
            {
                TextBuffer = new char[ rentedChars ],
                TextLength = rentedChars,
                Number = 0
            };

        private sealed class TestSettings : ISorterChunkCreationPhaseSettings
        {
            public IComparer<Record> Comparer { get; set; } = Comparer<Record>.Default;
            public long ProducerMemoryLimitBytes { get; set; }
            public int RecordCapacity { get; set; }
            public string InputPath { get; set; } = "";
            public int MaxPooledTextChars { get; set; } = 64 * 1024;

            // IRuntimeSettings
            public int QueueCapacity { get; set; } = 128;
            public int DegreeOfParallelism { get; set; } = 1;
            public string TempDirectory { get; set; } = "";
            public int FileBufferChars { get; set; } = 8 * 1024;
            public Encoding Encoding { get; set; } = Encoding.UTF8;
        }

        private sealed class FakeLineReader : ILineReader
        {
            private readonly Queue<TestLineBuffer> _buffers;

            public FakeLineReader( IEnumerable<TestLineBuffer> buffers )
                => _buffers = new Queue<TestLineBuffer>( buffers );

            public bool WasDisposed { get; private set; }

            public bool TryReadLine( out ILineBuffer? line )
            {
                if(_buffers.Count == 0)
                {
                    line = null;
                    return false;
                }

                line = _buffers.Dequeue();
                return true;
            }

            public void Dispose() => WasDisposed = true;
        }
    }
}
