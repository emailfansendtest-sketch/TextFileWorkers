using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class LongLinesFlagArgument : CommandLineArgumentFlagBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--long-lines" ];

        public LongLinesFlagArgument() : base( _names )
        { }

        public override void Apply( string? value, GeneratorOptions options )
            => options.EnableVeryLongLines = true;
    }
}
