using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter.UnitTests.Utilities.IO;

public class SorterFileSystemLayoutSafetyTests
{
    [Fact]
    public void Cleanup_RemovesOnlyOwnWorkspace_AndPreservesBaseFiles()
    {
        string root = Path.Combine( Path.GetTempPath(), $"tfw_layout_test_{Guid.NewGuid():N}" );
        Directory.CreateDirectory( root );
        string sentinelPath = Path.Combine( root, "keep-me.txt" );
        File.WriteAllText( sentinelPath, "important" );
        string unrelatedDir = Path.Combine( root, "another-job" );
        Directory.CreateDirectory( unrelatedDir );

        try
        {
            var layout = NewLayout( root );
            Assert.NotEqual( Path.GetFullPath( root ), layout.TempDirectory );
            Assert.Equal( Path.GetFullPath( root ), Path.GetDirectoryName( layout.TempDirectory ) );
            Assert.False( Directory.Exists( layout.TempDirectory ) );

            // Cleanup must not delete paths that this layout has not created.
            layout.RemoveTempDirectory();
            Assert.True( File.Exists( sentinelPath ) );

            layout.EnsureTempDirectoryExists();
            File.WriteAllText( Path.Combine( layout.TempDirectory, "run.txt" ), "data" );

            layout.RemoveTempDirectory();
            Assert.False( Directory.Exists( layout.TempDirectory ) );
            Assert.Equal( "important", File.ReadAllText( sentinelPath ) );
            Assert.True( Directory.Exists( unrelatedDir ) );
            Assert.True( Directory.Exists( root ) );
        }
        finally
        {
            Directory.Delete( root, recursive: true );
        }
    }

    [Fact]
    public void ConcurrentSortLayouts_UseDistinctWorkspaces()
    {
        var first = NewLayout( Path.GetTempPath() );
        var second = NewLayout( Path.GetTempPath() );
        Assert.NotEqual( first.TempDirectory, second.TempDirectory );
    }

    private static SorterFileSystemLayout NewLayout( string tempBase ) => new(
        NullLogger<SorterFileSystemLayout>.Instance,
        Options.Create( new SorterOptions
        {
            TempDirectory = tempBase,
            InputPath = "input.txt",
            OutputPath = "output.txt"
        } ) );
}
