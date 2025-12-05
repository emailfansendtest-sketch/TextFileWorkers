using Microsoft.Extensions.Options;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Factory that creates <see cref="SpanLineReader"/> instances for given file paths.
    /// </summary>
    public class SpanLineReaderFactory : ILineReaderFactory
    {
        private readonly SorterOptions _options;
        private readonly ILineBufferDepot _lineBufferDepot;
        private readonly IChunkedLineReconstructorFactory _reconstructorFactory;

        public SpanLineReaderFactory( IOptions<SorterOptions> options,
            ILineBufferDepot lineBufferDepot,
            IChunkedLineReconstructorFactory reconstructorFactory
            )
        { 
            _options = options.Value;
            _lineBufferDepot = lineBufferDepot;
            _reconstructorFactory = reconstructorFactory;
        }

        public ILineReader Create( string filePath )
        {
            var fileReader = new InputFileReader( 
                _options.FileBufferChars, 
                _options.Encoding, 
                filePath );

            return new SpanLineReader(
                    _options.FileBufferChars,
                    fileReader,
                    _lineBufferDepot,
                    _reconstructorFactory );
        }
    }
}