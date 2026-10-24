using Common.IO.Writers.Implementations;
using Common.IO.Writers.Interfaces;
using Microsoft.Extensions.Options;

namespace TextFileSorter.Utilities.IO.Writers
{
    /// <summary>
    /// Creates <see cref="IOutputFileWriter"/> instances configured from <see cref="SorterOptions"/>.
    /// </summary>
    internal class SorterOutputFileWriterFactory : IOutputFileWriterFactory
    {
        private readonly SorterOptions _options;

		public SorterOutputFileWriterFactory( IOptions<SorterOptions> options )
        {
            _options = options.Value;
        }

		public IOutputFileWriter Create( string path )
            => new OutputFileWriter( path, _options.FileBufferChars, _options.Encoding, _options.UseCrlf );
    }
}
