using Common.CommandLine.Arguments;
using System.Globalization;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class MinNumberArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--min-number" ];

        public MinNumberArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.MinNumber = ulong.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
