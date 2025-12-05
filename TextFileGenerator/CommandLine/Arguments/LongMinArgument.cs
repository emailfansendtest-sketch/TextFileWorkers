using Common.CommandLine.Arguments;
using TextFileGenerator.CommandLine.Helpers;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class LongMinArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--long-min" ];

        public LongMinArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
        {
            options.EnableVeryLongLines = true;
            options.VeryLongMinBytes = SizeParserHelper.ParseToBytes( requiredValue );
        }
    }
}
