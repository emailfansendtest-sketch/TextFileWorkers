using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal class MemoryLimitMbArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public MemoryLimitMbArgument()
            : base( new[] { "--memory-mb", "--memory-limit-mb" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.MemoryLimitMb = IntParserHelper.ParseInt( requiredValue );
    }
}
