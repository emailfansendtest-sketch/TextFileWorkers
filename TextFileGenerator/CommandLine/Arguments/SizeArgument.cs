using Common.CommandLine.Arguments;
using TextFileGenerator.CommandLine.Helpers;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal sealed class SizeArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--size", "-s" ];

        public SizeArgument() : base( _names ) { }

        public override bool IsRequired => true;

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.TargetSizeBytes = SizeParserHelper.ParseToBytes( requiredValue );
    }
}
