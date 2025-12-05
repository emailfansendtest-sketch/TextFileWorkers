
using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class CreateDopArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public CreateDopArgument()
            : base( new[] { "--create-dop", "--create-degree" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.CreateDegreeOfParallelism = IntParserHelper.ParseInt( requiredValue );
    }
}
