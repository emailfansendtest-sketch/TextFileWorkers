using System.Globalization;
using Common.CommandLine.Arguments;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Arguments
{
    internal sealed class FileBufferCharsArgument : CommandLineArgumentWithValueBase<GeneratorOptions>
    {
        private static readonly string[] _names = [ "--file-buffer-chars" ];
        
        public FileBufferCharsArgument() : base( _names ) { }

        protected override void ApplyRequired( string requiredValue, GeneratorOptions options )
            => options.FileBufferChars = int.Parse( requiredValue, CultureInfo.InvariantCulture );
    }
}
