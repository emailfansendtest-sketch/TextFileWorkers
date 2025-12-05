using Common.CommandLine.Arguments;

namespace TextFileSorter.CommandLine.Arguments
{
    internal class CrlfFlagArgument : CommandLineArgumentFlagBase<SorterOptions>
    {
        private static readonly string[] _names = [ "--crlf" ];
        
        public CrlfFlagArgument() : base( _names)
        { }

        public override void Apply( string? value, SorterOptions options )
            => options.UseCrlf = true;
    }
}
