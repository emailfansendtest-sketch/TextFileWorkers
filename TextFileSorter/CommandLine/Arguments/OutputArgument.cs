using Common.CommandLine.Arguments;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class OutputArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        private static readonly string[] _names = [ "--output", "-o" ];
        
        public OutputArgument() : base( _names ) { }

        public override bool IsRequired => true;

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.OutputPath = requiredValue;
    }
}
