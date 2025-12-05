using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class EncodingArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public EncodingArgument()
            : base( new[] { "--encoding" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.Encoding = EncodingParserHelper.Parse( requiredValue );
    }
}
