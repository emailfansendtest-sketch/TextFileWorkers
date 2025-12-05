using System.Globalization;
using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal class DupPoolArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--dup-pool" ];

        public DupPoolArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.DuplicatePoolSize = int.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
