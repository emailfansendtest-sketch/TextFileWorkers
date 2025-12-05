using Common.CommandLine.Arguments;
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Arguments
{
    internal sealed class FileBufferCharsArgument : CommandLineArgumentWithValueBase<SorterOptions>
    {
        public FileBufferCharsArgument()
            : base( new[] { "--file-buffer-chars" } )
        {
        }

        protected override void ApplyRequired( string requiredValue, SorterOptions options )
            => options.FileBufferChars = IntParserHelper.ParseInt( requiredValue );
    }
}
