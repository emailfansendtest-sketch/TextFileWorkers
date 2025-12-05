using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class MaxRetainedLongLineCharsArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MaxRetainedLongLineCharsArgument()
            : base( new[] { "--max-retained-long-line-chars" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MaxRetainedLongLineChars = IntParserHelper.ParseInt( requiredValue );
    }
}
