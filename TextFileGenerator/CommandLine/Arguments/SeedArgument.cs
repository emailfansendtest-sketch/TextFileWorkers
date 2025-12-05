using Common.CommandLine.Arguments;
using System.Globalization;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class SeedArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--seed" ];

        public SeedArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.Seed = ulong.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
