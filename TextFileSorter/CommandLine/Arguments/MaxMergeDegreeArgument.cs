using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class MaxMergeDegreeArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MaxMergeDegreeArgument()
            : base( new[] { "--max-merge-degree" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MaxMergeDegree = IntParserHelper.ParseInt( requiredValue );
    }
}
