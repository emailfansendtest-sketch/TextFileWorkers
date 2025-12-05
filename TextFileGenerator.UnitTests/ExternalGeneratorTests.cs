using Microsoft.Extensions.Logging.Abstractions;
using TextFileGenerator.App;
using TextFileGenerator.CreatePartsPhase;
using TextFileGenerator.MergePartsPhase;
using TextFileGenerator.Utilities.IO;

namespace TextFileGenerator.UnitTests;

public sealed class ExternalGeneratorTests
{
    [Fact]
    public async Task GenerateAsync_WhenPhase1ReturnsNoParts_WritesEmptyOutputAndSkipsPhase2()
    {
        using var td = new TempDir();

        var outputPath = Path.Combine( td.Path, "out", "final.txt" );
        var tempDir = Path.Combine( td.Path, "tmp" );

        var ws = new RecordingFileSystemLayout( outputPath, tempDir );
        var phase1 = new StubPartGenerationPhaseRunner( Array.Empty<string>() );
        var phase2 = new ThrowingPartMergePhaseRunner();

        var sut = new ExternalGenerator(
            phase1,
            phase2,
            ws,
            NullLogger<ExternalGenerator>.Instance );

        await sut.GenerateAsync( CancellationToken.None );

        Assert.True( ws.OutputDirEnsured );
        Assert.True( ws.TempDirEnsured );

        Assert.True( File.Exists( outputPath ) );
        Assert.Equal( 0, new FileInfo( outputPath ).Length );

        Assert.False( ws.ReplaceFinalCalled );
        Assert.False( ws.TempDirRemovedCalled );
    }

    [Fact]
    public async Task GenerateAsync_WhenPartsExist_RunsPhase2_ThenReplacesFinal_ThenCleansTemp()
    {
        using var td = new TempDir();

        var outputPath = Path.Combine( td.Path, "out", "final.txt" );
        var tempDir = Path.Combine( td.Path, "tmp" );

        Directory.CreateDirectory( tempDir );

        var ws = new RecordingFileSystemLayout( outputPath, tempDir );

        var parts = new[]
        {
            Path.Combine(tempDir, "partB.bin"),
            Path.Combine(tempDir, "partA.bin"),
        };

        var phase1 = new StubPartGenerationPhaseRunner( parts );

        var expectedFinalContent = "HELLO_FINAL";
        var phase2 = new StubPartMergePhaseRunner(
            outputTempFinalPath: Path.Combine( tempDir, "tempFinal.bin" ),
            content: expectedFinalContent );

        var sut = new ExternalGenerator(
            phase1,
            phase2,
            ws,
            NullLogger<ExternalGenerator>.Instance );

        await sut.GenerateAsync( CancellationToken.None );

        Assert.True( ws.OutputDirEnsured );
        Assert.True( ws.TempDirEnsured );

        Assert.True( phase2.WasCalled );
        Assert.Equal( parts.OrderBy( p => p, StringComparer.Ordinal ), phase2.ReceivedParts!.OrderBy( p => p, StringComparer.Ordinal ) );

        Assert.True( ws.ReplaceFinalCalled );
        Assert.True( ws.TempDirRemovedCalled );

        Assert.True( File.Exists( outputPath ) );
        Assert.Equal( expectedFinalContent, await File.ReadAllTextAsync( outputPath ) );
    }

    private sealed class StubPartGenerationPhaseRunner : IPartGenerationPhaseRunner
    {
        private readonly IEnumerable<string> _parts;
        public StubPartGenerationPhaseRunner( IEnumerable<string> parts ) => _parts = parts;

        public Task<IEnumerable<string>> RunAsync( CancellationToken ct ) => Task.FromResult( _parts );
    }

    private sealed class ThrowingPartMergePhaseRunner : IPartMergePhaseRunner
    {
        public Task<string> RunAsync( List<string> parts, CancellationToken ct )
            => throw new InvalidOperationException( "Phase2 should not be called in this test." );
    }

    private sealed class StubPartMergePhaseRunner : IPartMergePhaseRunner
    {
        private readonly string _outputTempFinalPath;
        private readonly string _content;

        public bool WasCalled { get; private set; }
        public List<string>? ReceivedParts { get; private set; }

        public StubPartMergePhaseRunner( string outputTempFinalPath, string content )
        {
            _outputTempFinalPath = outputTempFinalPath;
            _content = content;
        }

        public async Task<string> RunAsync( List<string> parts, CancellationToken ct )
        {
            WasCalled = true;
            ReceivedParts = parts.ToList();

            Directory.CreateDirectory( Path.GetDirectoryName( _outputTempFinalPath )! );
            await File.WriteAllTextAsync( _outputTempFinalPath, _content, ct );
            return _outputTempFinalPath;
        }
    }

    private sealed class RecordingFileSystemLayout : IGeneratorFileSystemLayout
    {
        public RecordingFileSystemLayout( string outputPath, string tempDirectory )
        {
            OutputPath = outputPath;
            TempDirectory = tempDirectory;
        }

        public string OutputPath { get; }
        public string TempDirectory { get; }

        public bool OutputDirEnsured { get; private set; }
        public bool TempDirEnsured { get; private set; }
        public bool ReplaceFinalCalled { get; private set; }
        public bool TempDirRemovedCalled { get; private set; }

        public void EnsureOutputDirectoryExists()
        {
            OutputDirEnsured = true;
            Directory.CreateDirectory( Path.GetDirectoryName( OutputPath )! );
        }

        public void EnsureTempDirectoryExists()
        {
            TempDirEnsured = true;
            Directory.CreateDirectory( TempDirectory );
        }

        public string CreatePartPath( int partIndex )
            => Path.Combine( TempDirectory, $"part_{partIndex:D4}.tmp" );

        public string CreateTempFinalPath()
            => Path.Combine( TempDirectory, "tempFinal.tmp" );

        public void ReplaceFinal( string tempFinalPath )
        {
            ReplaceFinalCalled = true;
            Directory.CreateDirectory( Path.GetDirectoryName( OutputPath )! );
            File.Copy( tempFinalPath, OutputPath, overwrite: true );
        }

        public void TryRemoveTempDirectory()
        {
            TempDirRemovedCalled = true;
            if(Directory.Exists( TempDirectory ))
            {
                try { Directory.Delete( TempDirectory, recursive: true ); } catch { /* ignore */ }
            }
        }

        public void TryDeleteFiles( IEnumerable<string> paths )
        {
            foreach(var p in paths)
            {
                try { if(File.Exists( p )) File.Delete( p ); } catch { /* ignore */ }
            }
        }
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine( System.IO.Path.GetTempPath(), "tfg-tests", Guid.NewGuid().ToString( "N" ) );

        public TempDir() => Directory.CreateDirectory( Path );

        public void Dispose()
        {
            try { Directory.Delete( Path, recursive: true ); } catch { /* ignore */ }
        }
    }
}
