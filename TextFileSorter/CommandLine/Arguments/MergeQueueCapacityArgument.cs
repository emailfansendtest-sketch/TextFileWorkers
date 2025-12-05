using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class MergeQueueCapacityArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MergeQueueCapacityArgument()
            : base( new[] { "--merge-queue", "--merge-queue-capacity" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MergeQueueCapacity = IntParserHelper.ParseInt( requiredValue );
    }
}
