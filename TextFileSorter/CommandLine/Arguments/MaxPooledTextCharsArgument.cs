using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class MaxPooledTextCharsArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MaxPooledTextCharsArgument()
            : base( new[] { "--max-pooled-text-chars" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MaxPooledTextChars = IntParserHelper.ParseInt( requiredValue );
    }
}
