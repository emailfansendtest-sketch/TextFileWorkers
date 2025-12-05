using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class EncodingArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--encoding" ];

        public EncodingArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.Encoding = EncodingParserHelper.Parse( requiredValue );
    }
}
