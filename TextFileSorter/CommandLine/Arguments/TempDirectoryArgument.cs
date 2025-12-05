using Common.CommandLine.Arguments;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class TempDirectoryArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public TempDirectoryArgument()
            : base( new[] { "--temp-dir", "--temp", "--tempdirectory" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.TempDirectory = requiredValue;
    }
}
