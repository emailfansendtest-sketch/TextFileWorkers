using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal sealed class OutputArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--output", "-o" ];
        
        public OutputArgument() : base( _names ) { }

        public override bool IsRequired => true;

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.OutputPath = requiredValue;
    }
}
