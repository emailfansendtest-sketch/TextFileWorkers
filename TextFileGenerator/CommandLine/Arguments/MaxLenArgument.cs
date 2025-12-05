using Common.CommandLine.Arguments;
using System.Globalization;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class MaxLenArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--max-len" ];

        public MaxLenArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.MaxTextLen = int.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
