using Common.CommandLine.Arguments;
using TextFileGenerator.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine
{
    /// <summary>
    /// Registers supported command-line arguments for the generator and exposes them as a list.
    /// </summary>
    internal static class GeneratorCommandLineArgumentRegistry
    {
        public static IReadOnlyList<ICommandLineArgument<GeneratorOptions>> CommandLineArguments =>
        [
            // required
            new OutputArgument(),
            new SizeArgument(),

            // optional
            new TempDirectoryArgument(),
            new DopArgument(),
            new QueueCapacityArgument(),
            new FileBufferCharsArgument(),
            new EncodingArgument(),
            new DupPoolArgument(),
            new DupRateArgument(),
            new MinLenArgument(),
            new MaxLenArgument(),
            new ChunkCharsArgument(),
            new CrlfFlagArgument(),
            new SeedArgument(),
            new MinNumberArgument(),
            new MaxNumberArgument(),

            // long-line mode
            new LongLinesFlagArgument(),
            new LongRateArgument(),
            new LongMinArgument(),
            new LongMaxArgument(),
        ];

    }
}
