using Common.CommandLine.Arguments;
using TextFileSorter.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class ComparisonArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public ComparisonArgument()
            : base( new[] { "--comparison" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.Comparison = ComparisonParserHelper.Parse( requiredValue );
    }
}
