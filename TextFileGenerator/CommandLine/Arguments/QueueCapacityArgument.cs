using Common.CommandLine.Arguments;
using System.Globalization;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal sealed class QueueCapacityArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--queue-capacity" ];

        public QueueCapacityArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.QueueCapacity = int.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
