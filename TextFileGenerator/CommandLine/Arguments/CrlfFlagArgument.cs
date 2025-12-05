using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class CrlfFlagArgument : CommandLineArgumentFlagBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--crlf" ];
        
        public CrlfFlagArgument() : base( _names)
        { }

        public override void Apply( string? value, GeneratorOptions options )
            => options.UseCrlf = true;
    }
}
