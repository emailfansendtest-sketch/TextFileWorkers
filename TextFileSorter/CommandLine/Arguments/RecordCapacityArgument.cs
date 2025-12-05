using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class RecordCapacityArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public RecordCapacityArgument()
            : base( new[] { "--record-capacity" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.RecordCapacity = IntParserHelper.ParseInt( requiredValue );
    }
}
