using Microsoft.Extensions.Logging.Abstractions;

using TextFileGenerator.Options;
using TextFileGenerator.Utilities.IO;

namespace TextFileGenerator.Tests;

public class FileSystemLayoutTests
{
    [Fact]
    public void CreatePartPath_Uses_TempDirectory_And_Index()
    {
        string baseDir = Path.Combine(Path.GetTempPath(), "tfg_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseDir);

        try
        {
            var opts = new GeneratorOptions
            {
                OutputPath = Path.Combine(baseDir, "out.txt"),
                TempBaseDirectory = baseDir
            };

            var layout = new GeneratorFileSystemLayout(
                Microsoft.Extensions.Options.Options.Create(opts), 
                NullLogger<GeneratorFileSystemLayout>.Instance);

            string p = layout.CreatePartPath(12);

            Assert.Contains(layout.TempDirectory, p);

            Assert.StartsWith( "part_0012", Path.GetFileName( p ) );
            Assert.EndsWith(".txt", p, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            try { Directory.Delete(baseDir, true); } catch { /* ignore */ }
        }
    }

    [Fact]
    public void ReplaceFinal_Moves_Temp_To_Output()
    {
        string baseDir = Path.Combine(Path.GetTempPath(), "tfg_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseDir);

        try
        {
            var opts = new GeneratorOptions
            {
                OutputPath = Path.Combine(baseDir, "out.txt"),
                TempBaseDirectory = baseDir
            };

            var layout = new GeneratorFileSystemLayout( 
                Microsoft.Extensions.Options.Options.Create( opts ), 
                NullLogger<GeneratorFileSystemLayout>.Instance );
            layout.EnsureOutputDirectoryExists();
            layout.EnsureTempDirectoryExists();

            string tempFinal = layout.CreateTempFinalPath();
            File.WriteAllText(tempFinal, "hello");

            layout.ReplaceFinal(tempFinal);

            Assert.False(File.Exists(tempFinal));
            Assert.True(File.Exists(layout.OutputPath));
            Assert.Equal("hello", File.ReadAllText(layout.OutputPath));
        }
        finally
        {
            try { Directory.Delete(baseDir, true); } catch { /* ignore */ }
        }
    }
}
