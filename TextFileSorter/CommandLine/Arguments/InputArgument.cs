using Common.CommandLine.Arguments;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class InputArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        private static readonly string[] _names = [ "--input", "-i" ];
        
        public InputArgument() : base( _names ) { }

        public override bool IsRequired => true;

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.InputPath = requiredValue;
    }
}
