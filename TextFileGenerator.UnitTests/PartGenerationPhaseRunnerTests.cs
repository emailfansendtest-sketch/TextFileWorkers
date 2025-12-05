using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TextFileGenerator.CreatePartsPhase;
using TextFileGenerator.Options;
using Common.ParallelJobs.Interfaces;
using Xunit;
using TextFileGenerator.Utilities.IO;

namespace TextFileGenerator.UnitTests;

public sealed class PartGenerationPhaseRunnerTests
{
    [Fact]
    public async Task RunAsync_WhenTargetSizeIsZero_ReturnsEmpty_AndDoesNotScheduleAnything()
    {
        var settings = new GeneratorOptions
        {
            TargetSizeBytes = 0,
            DegreeOfParallelism = 4,
            Seed = 123
        };
        var options = Microsoft.Extensions.Options.Options.Create(settings);

        var ws = new FakeFileSystemLayout();

        var queueFactory = new Mock<IJobQueueFactory<PartGenerationJob>>( MockBehavior.Strict );
        var schedulerFactory = new Mock<IJobSchedulerFactory<PartGenerationJob>>( MockBehavior.Strict );

        var sut = new PartGenerationPhaseRunner(
            options,
            ws,
            queueFactory.Object,
            schedulerFactory.Object,
            NullLogger<PartGenerationPhaseRunner>.Instance );

        var result = ( await sut.RunAsync( CancellationToken.None ) ).ToArray();

        Assert.Empty( result );
        queueFactory.VerifyNoOtherCalls();
        schedulerFactory.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RunAsync_SplitsTargetAcrossParts_EnqueuesAllJobs_CompletesScheduler_ReturnsSortedPaths()
    {
        var settings = new GeneratorOptions
        {
            TargetSizeBytes = 10,
            DegreeOfParallelism = 3,
            Seed = 777
        };
        var options = Microsoft.Extensions.Options.Options.Create( settings );

        // Make CreatePartPath return intentionally "unsorted" names by index to prove post sort.
        var ws = new FakeFileSystemLayout
        {
            PartPathsByIndex =
            {
                [0] = "b.part",
                [1] = "a.part",
                [2] = "c.part"
            }
        };

        var enqueued = new List<PartGenerationJob>();
        var completed = false;

        var queue = new Mock<IJobQueue<PartGenerationJob>>( MockBehavior.Strict );
        queue.Setup( q => q.EnqueueAsync( It.IsAny<PartGenerationJob>(), It.IsAny<CancellationToken>() ) )
            .Returns( ValueTask.CompletedTask )
            .Callback<PartGenerationJob, CancellationToken>( ( job, _ ) => enqueued.Add( job ) );

        queue.Setup( q => q.Complete() )
            .Callback( () => completed = true );

        var scheduler = new Mock<IJobScheduler<PartGenerationJob>>( MockBehavior.Strict );
        scheduler.Setup( s => s.PerformScheduling( It.IsAny<CancellationToken>() ) );
        scheduler.Setup( s => s.CompleteAsync() ).Returns( Task.CompletedTask );

        var queueFactory = new Mock<IJobQueueFactory<PartGenerationJob>>( MockBehavior.Strict );
        queueFactory.Setup( f => f.Create() ).Returns( queue.Object );

        var schedulerFactory = new Mock<IJobSchedulerFactory<PartGenerationJob>>( MockBehavior.Strict );
        schedulerFactory.Setup( f => f.Create( queue.Object ) ).Returns( scheduler.Object );

        var sut = new PartGenerationPhaseRunner(
            options,
            ws,
            queueFactory.Object,
            schedulerFactory.Object,
            NullLogger<PartGenerationPhaseRunner>.Instance );

        var paths = ( await sut.RunAsync( CancellationToken.None ) ).ToArray();

        Assert.True( completed );
        Assert.Equal( new[] { "a.part", "b.part", "c.part" }, paths );

        Assert.Equal( 3, enqueued.Count );
        Assert.Equal( new[] { 0, 1, 2 }, enqueued.Select( j => j.PartIndex ).OrderBy( x => x ).ToArray() );

        // target split: 10/3 = 3 remainder 1 -> [3,3,4]
        var targetsByIndex = enqueued.OrderBy( j => j.PartIndex ).Select( j => j.TargetBytes ).ToArray();
        Assert.Equal( new long[] { 3, 3, 4 }, targetsByIndex );
        Assert.Equal( 10, enqueued.Sum( j => j.TargetBytes ) );

        // seeds should differ per part
        Assert.Equal( 3, enqueued.Select( j => j.Seed ).Distinct().Count() );

        scheduler.Verify( s => s.PerformScheduling( It.IsAny<CancellationToken>() ), Times.Once );
        scheduler.Verify( s => s.CompleteAsync(), Times.Once );
        queue.Verify( q => q.Complete(), Times.Once );
    }

    private sealed class FakeFileSystemLayout : IGeneratorFileSystemLayout
    {
        public string OutputPath { get; set; } = "out.txt";
        public string TempDirectory { get; set; } = "tmp";

        public bool OutputDirEnsured { get; private set; }
        public bool TempDirEnsured { get; private set; }

        public Dictionary<int, string> PartPathsByIndex { get; } = new();

        public void EnsureOutputDirectoryExists() => OutputDirEnsured = true;
        public void EnsureTempDirectoryExists() => TempDirEnsured = true;

        public string CreatePartPath( int partIndex )
            => PartPathsByIndex.TryGetValue( partIndex, out var p ) ? p : $"part_{partIndex}.tmp";

        public string CreateTempFinalPath() => "tempFinal.tmp";
        public void ReplaceFinal( string tempFinalPath ) { }
        public void TryRemoveTempDirectory() { }
        public void TryDeleteFiles( IEnumerable<string> paths ) { }
    }
}
