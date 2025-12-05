using Common.CommandLine.Arguments;
using TextFileGenerator.CommandLine.Helpers;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class LongMaxArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--long-max" ];

        public LongMaxArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
        {
            options.EnableVeryLongLines = true;
            options.VeryLongMaxBytes = SizeParserHelper.ParseToBytes( requiredValue );
        }
    }
}
