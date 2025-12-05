
using TextFileGenerator.CommandLine.Helpers;

namespace TextFileGenerator.Tests;

public class SizeParserTests
{
    [Theory]
    [InlineData("0", 0L)]
    [InlineData("1", 1L)]
    [InlineData("1B", 1L)]
    [InlineData("1KB", 1_000L)]
    [InlineData("1MB", 1_000_000L)]
    [InlineData("1GB", 1_000_000_000L)]
    [InlineData("1TB", 1_000_000_000_000L)]
    [InlineData("1KiB", 1_024L)]
    [InlineData("1MiB", 1_048_576L)]
    [InlineData("1GiB", 1_073_741_824L)]
    [InlineData("1TiB", 1_099_511_627_776L)]
    [InlineData("1.5MB", 1_500_000L)]
    [InlineData("1_000", 1_000L)]
    public void ParseToBytes_Parses_Common_Forms(string input, long expected)
    {
        long actual = SizeParserHelper.ParseToBytes(input);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("MB")]
    [InlineData("not-a-number")]
    [InlineData("12XB")]
    public void ParseToBytes_Throws_On_Invalid(string input)
    {
        Assert.ThrowsAny<Exception>(() => SizeParserHelper.ParseToBytes(input));
    }
}
