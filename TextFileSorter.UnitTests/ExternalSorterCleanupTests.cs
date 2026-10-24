using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.UnitTests.TestDoubles.FileSystem;

namespace TextFileSorter.UnitTests;

public class ExternalSorterCleanupTests
{
    [Fact]
    public async Task SortAsync_WhenRunCreationFails_CleansUpWorkspace()
    {
        var workspace = new CapturingLayout();
        var create = new Mock<ISorterChunkCreationPhaseRunner>();
        create.Setup( x => x.RunAsync( It.IsAny<CancellationToken>() ) )
            .ThrowsAsync( new IOException( "Simulated failure" ) );
        var merge = new Mock<ISorterChunkMergePhaseRunner>();
        var sorter = new ExternalSorter( create.Object, merge.Object, workspace,
            NullLogger<ExternalSorter>.Instance );

        await Assert.ThrowsAsync<IOException>( () => sorter.SortAsync( CancellationToken.None ) );

        Assert.Equal( 1, workspace.EnsureTempDirectoryExistsCalls );
        Assert.Equal( 1, workspace.RemoveTempDirectoryCalls );
        merge.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task SortAsync_WhenInputIsEmpty_CleansUpWorkspace()
    {
        string output = Path.Combine( Path.GetTempPath(), $"tfw_empty_{Guid.NewGuid():N}.txt" );
        try
        {
            var workspace = new CapturingLayout( outputPath: output );
            var create = new Mock<ISorterChunkCreationPhaseRunner>();
            create.Setup( x => x.RunAsync( It.IsAny<CancellationToken>() ) )
                .ReturnsAsync( Array.Empty<string>() );
            var merge = new Mock<ISorterChunkMergePhaseRunner>();
            var sorter = new ExternalSorter( create.Object, merge.Object, workspace,
                NullLogger<ExternalSorter>.Instance );

            await sorter.SortAsync( CancellationToken.None );

            Assert.True( File.Exists( output ) );
            Assert.Equal( 0, new FileInfo( output ).Length );
            Assert.Equal( 1, workspace.RemoveTempDirectoryCalls );
            merge.VerifyNoOtherCalls();
        }
        finally
        {
            if( File.Exists( output ) ) File.Delete( output );
        }
    }
}
