using System.Globalization;
using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class ChunkCharsArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--chunk-chars" ];

        public ChunkCharsArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.TextChunkChars = int.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
