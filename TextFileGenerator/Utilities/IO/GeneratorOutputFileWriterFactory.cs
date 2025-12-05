using Common.IO.Writers.Implementations;
using Common.IO.Writers.Interfaces;
using Microsoft.Extensions.Options;
using TextFileGenerator.Options;

namespace TextFileGenerator.Utilities.IO
{
    /// <summary>
    /// Creates <see cref="IOutputFileWriter"/> instances configured from <see cref="GeneratorOptions"/>.
    /// </summary>
    internal class GeneratorOutputFileWriterFactory : IOutputFileWriterFactory
    {
        private readonly GeneratorOptions _options;

        public GeneratorOutputFileWriterFactory( IOptions<GeneratorOptions> options )
        {
            _options = options.Value;
        }

        public IOutputFileWriter Create( string path )
            => new OutputFileWriter( path, 
                _options.FileBufferChars, 
                _options.Encoding, 
                _options.UseCrlf );
    }
}
