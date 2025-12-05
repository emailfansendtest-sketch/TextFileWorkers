using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class MergeDopArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MergeDopArgument()
            : base( new[] { "--merge-dop", "--merge-degree" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MergeDegreeOfParallelism = IntParserHelper.ParseInt( requiredValue );
    }
}
