using System.Globalization;
using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class DupRateArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--dup-rate" ];

        public DupRateArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.DuplicateRate = double.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
