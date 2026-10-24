using System.Text;
using Microsoft.Extensions.Options;
using TextFileSorter.CommandLine.Helpers;
using TextFileSorter.Utilities.IO.Writers;

namespace TextFileSorter.UnitTests.Utilities.IO;

public class SorterCrlfOptionTests
{
    [Fact]
    public void CommandLine_CrlfOptionIsRegistered()
    {
        var options = new SorterOptions { TempDirectory = Path.GetTempPath() };
        SorterCommandLineHelper.UpdateFromArgs( ref options, [
            "--input", "input.txt", "--output", "output.txt", "--crlf" ] );
        Assert.True( options.UseCrlf );
    }

    [Theory]
    [InlineData( true, "5. Apple\r\n" )]
    [InlineData( false, "5. Apple\n" )]
    public void WriterFactory_RespectsLineEndingOption( bool useCrlf, string expected )
    {
        var file = Path.Combine( Path.GetTempPath(), $"tfw_lineend_{Guid.NewGuid():N}.txt" );
        try
        {
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = Path.GetTempPath(),
                FileBufferChars = 4096,
                Encoding = new UTF8Encoding( false ),
                UseCrlf = useCrlf
            } );
            var factory = new SorterOutputFileWriterFactory( options );
            using( var writer = factory.Create( file ) )
            {
                writer.WriteLine( 5, "Apple".AsSpan() );
            }
            Assert.Equal( expected, File.ReadAllText( file ) );
        }
        finally
        {
            if( File.Exists( file ) ) File.Delete( file );
        }
    }
}
