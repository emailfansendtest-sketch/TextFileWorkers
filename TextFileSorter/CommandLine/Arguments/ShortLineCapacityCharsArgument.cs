using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal class ShortLineCapacityCharsArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public ShortLineCapacityCharsArgument()
            : base( new[] { "--short-line-cap", "--short-line-cap-chars" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.ShortLineCapacityChars = IntParserHelper.ParseInt( requiredValue );
    }
}
