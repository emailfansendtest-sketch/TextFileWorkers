using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal sealed class TempDirectoryArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--temp" ];
        
        public TempDirectoryArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.TempBaseDirectory = requiredValue;
    }
}
