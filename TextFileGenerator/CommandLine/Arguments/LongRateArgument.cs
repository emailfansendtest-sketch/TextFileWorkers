using Common.CommandLine.Arguments;
using System.Globalization;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class LongRateArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--long-rate" ];

        public LongRateArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
        {
            options.EnableVeryLongLines = true;
            options.VeryLongLineRate = double.Parse( requiredValue, CultureInfo.InvariantCulture );
        }
    }
}
