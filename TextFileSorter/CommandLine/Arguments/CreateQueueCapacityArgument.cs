using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class CreateQueueCapacityArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public CreateQueueCapacityArgument()
            : base( new[] { "--create-queue", "--create-queue-capacity" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.CreateQueueCapacity = IntParserHelper.ParseInt( requiredValue );
    }
}
