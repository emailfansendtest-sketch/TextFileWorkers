
using Common.CommandLine.Arguments;
using TextFileSorter.CommandLine.Arguments;

namespace TextFileSorter.CommandLine
{
    /// <summary>
    /// Registry of command-line argument handlers supported by the sorter application.
    /// </summary>
    internal class SorterCommandLineArgumentRegistry
    {
        public static IReadOnlyList<ICommandLineArgument<SorterOptions>> CommandLineArguments =>
        [
            // required
            new InputArgument(),
            new OutputArgument(),

            // optional
            new TempDirectoryArgument(),
            new MemoryLimitMbArgument(),
            new ShortLineCapacityCharsArgument(),
            new FileBufferCharsArgument(),
            new RecordCapacityArgument(),
            new MaxMergeDegreeArgument(),
            new MaxRetainedLongLineCharsArgument(),
            new MaxPooledTextCharsArgument(),
            new CreateDopArgument(),
            new CreateQueueCapacityArgument(),
            new MergeDopArgument(),
            new MergeQueueCapacityArgument(),
            new EncodingArgument(),
            new ComparisonArgument(),
            new CrlfFlagArgument(),
        ];
    }
}
