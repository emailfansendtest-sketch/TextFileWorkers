using Microsoft.Extensions.Logging.Abstractions;
using TextFileGenerator.MergePartsPhase;
using TextFileGenerator.Utilities.IO;
using Xunit;

namespace TextFileGenerator.UnitTests;

public sealed class PartMergePhaseRunnerTests
{
    [Fact]
    public async Task RunAsync_WhenPartsEmpty_Throws()
    {
        var ws = new FakeFileSystemLayout();
        var settings = new FakePartMergeSettings { FileBufferChars = 4096 };

        var sut = new PartMergePhaseRunner( ws, settings, NullLogger<PartMergePhaseRunner>.Instance );

        await Assert.ThrowsAsync<InvalidOperationException>( () => sut.RunAsync( new List<string>(), CancellationToken.None ) );
    }

    [Fact]
    public async Task RunAsync_ConcatenatesInOrdinalPathOrder_AndDeletesInputs()
    {
        using var td = new TempDir();

        var a = Path.Combine( td.Path, "a.part" );
        var b = Path.Combine( td.Path, "b.part" );
        var c = Path.Combine( td.Path, "c.part" );

        await File.WriteAllTextAsync( a, "A" );
        await File.WriteAllTextAsync( b, "B" );
        await File.WriteAllTextAsync( c, "C" );

        // intentionally unsorted input list
        var parts = new List<string> { b, c, a };

        var outPath = Path.Combine( td.Path, "final.tmp" );
        var ws = new FakeFileSystemLayout( outPath );
        var settings = new FakePartMergeSettings { FileBufferChars = 4096 };

        var sut = new PartMergePhaseRunner( ws, settings, NullLogger<PartMergePhaseRunner>.Instance );

        var produced = await sut.RunAsync( parts, CancellationToken.None );

        Assert.Equal( outPath, produced );
        Assert.True( File.Exists( outPath ) );

        var content = await File.ReadAllTextAsync( outPath );
        Assert.Equal( "ABC", content ); // a then b then c

        // inputs should be deleted by ws.TryDeleteFiles(...)
        Assert.False( File.Exists( a ) );
        Assert.False( File.Exists( b ) );
        Assert.False( File.Exists( c ) );

        Assert.True( ws.TryDeleteFilesCalled );
    }

    private sealed class FakePartMergeSettings : IPartMergeSettings
    {
        public int FileBufferChars { get; set; }
    }

    private sealed class FakeFileSystemLayout : IGeneratorFileSystemLayout
    {
        public FakeFileSystemLayout( string tempFinalPath = "tempFinal.tmp" )
        {
            _tempFinalPath = tempFinalPath;
        }

        private readonly string _tempFinalPath;

        public string OutputPath { get; set; } = "out.txt";
        public string TempDirectory { get; set; } = "tmp";

        public bool TryDeleteFilesCalled { get; private set; }

        public void EnsureOutputDirectoryExists() { }
        public void EnsureTempDirectoryExists() { }

        public string CreatePartPath( int partIndex ) => $"part_{partIndex}.tmp";
        public string CreateTempFinalPath() => _tempFinalPath;
        public void ReplaceFinal( string tempFinalPath ) { }
        public void TryRemoveTempDirectory() { }

        public void TryDeleteFiles( IEnumerable<string> paths )
        {
            TryDeleteFilesCalled = true;
            foreach(var p in paths)
            {
                try { if(File.Exists( p )) File.Delete( p ); } catch { /* ignore */ }
            }
        }
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine( System.IO.Path.GetTempPath(), "tfg-merge-tests", Guid.NewGuid().ToString( "N" ) );

        public TempDir() => Directory.CreateDirectory( Path );

        public void Dispose()
        {
            try { Directory.Delete( Path, recursive: true ); } catch { /* ignore */ }
        }
    }
}
