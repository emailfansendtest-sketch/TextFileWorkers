using TextFileGenerator.Options;
using TextFileGenerator.Utilities.Generation;

namespace TextFileGenerator.Tests;

public class DuplicateTextTokenSourceTests
{
    [Fact]
    public void DuplicateRate_One_With_PoolSize_One_Always_Returns_Same_Token()
    {
        var options = new GeneratorOptions
        {
            Seed = 123,
            MinNumber = 1,
            MaxNumber = 10,
            MinTextLen = 5,
            MaxTextLen = 5,
            DuplicatePoolSize = 1,
            DuplicateRate = 1.0,
            EnableVeryLongLines = false
        };
        
        var source = new DuplicateTextTokenSource( 
            Microsoft.Extensions.Options.Options.Create(options) );

        var rng = new XorShift64Star(options.Seed);

        source.NextLineGenerationParameters(ref rng, out _, out int len1, out uint seed1);
        source.NextLineGenerationParameters(ref rng, out _, out int len2, out uint seed2);
        source.NextLineGenerationParameters(ref rng, out _, out int len3, out uint seed3);

        Assert.Equal(len1, len2);
        Assert.Equal(len2, len3);
        Assert.Equal(seed1, seed2);
        Assert.Equal(seed2, seed3);
    }

    [Fact]
    public void VeryLongLineMode_Overrides_Text_Length()
    {
        const long bytes = 1_000_000;

        var options = new GeneratorOptions
        {
            Seed = 555,
            MinNumber = 1,
            MaxNumber = 10,
            MinTextLen = 5,
            MaxTextLen = 10,
            DuplicatePoolSize = 0,
            DuplicateRate = 0.0,
            EnableVeryLongLines = true,
            VeryLongLineRate = 1.0,
            VeryLongMinBytes = bytes,
            VeryLongMaxBytes = bytes
        };

        var source = new DuplicateTextTokenSource( 
            Microsoft.Extensions.Options.Options.Create( options ) );

        var rng = new XorShift64Star(options.Seed);
        source.NextLineGenerationParameters(ref rng, out _, out int textLenChars, out _);

        Assert.Equal((int)bytes, textLenChars);
    }
}
