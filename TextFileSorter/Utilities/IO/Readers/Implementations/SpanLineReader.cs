using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Span-based implementation of <see cref="ILineReader"/> that reads lines into
    /// pooled buffers and delegates long-line reconstruction to <see cref="IChunkedLineReconstructor"/>.
    /// </summary>
    public sealed class SpanLineReader : ILineReader
    {
        private readonly char[] _buffer;
        private int _pos;

        private readonly IInputFileReader _inputFileReader;
        private readonly ILineBufferDepot _lineBufferDepot;

        private readonly IChunkedLineReconstructor _reconstructor;

        public SpanLineReader(
            int fileBufferChars,
            IInputFileReader inputFileReader,
            ILineBufferDepot lineBufferRepository,
            IChunkedLineReconstructorFactory reconstructorFactory
            )
        {
            _inputFileReader = inputFileReader;
            _lineBufferDepot = lineBufferRepository;
            _reconstructor = reconstructorFactory.Create();

            _buffer = new char[ fileBufferChars ];
        }

        public bool TryReadLine( out ILineBuffer? line )
        {
            line = null;

            while(true)
            {
                if( _pos >= _inputFileReader.Length )
                {
                    _pos = 0;
                    if( !_inputFileReader.Fill( _buffer ) )
                    {
                        // EOF: return unfinished long line if any
                        if( _reconstructor.TryCompleteAtEof( out var eofLine ) )
                        {
                            line = eofLine;
                            return true;
                        }
                        return false;
                    }
                }

                var remaining = _buffer.AsSpan( _pos, _inputFileReader.Length - _pos );
                int nl = remaining.IndexOf( '\n' );

                if(nl >= 0)
                {
                    var lineSpan = remaining.Slice( 0, nl );
                    _pos += nl + 1;

                    // If we were assembling, complete it
                    if( _reconstructor.TryCompleteLine( lineSpan, out var rebuilt ) )
                    {
                        line = rebuilt!;
                        return true;
                    }

                    // Single-buffer line
                    if( lineSpan.Length > 0 && lineSpan[ ^1 ] == '\r' )
                    {
                        lineSpan = lineSpan[ ..^1 ];
                    }

                    line = _lineBufferDepot.Lease( lineSpan );
                    return true;
                }
                else
                {
                    // No newline in this buffer: feed reconstructor and continue
                    _reconstructor.AppendChunk( remaining );
                    _pos = _inputFileReader.Length;
                }
            }
        }

        public void Dispose()
        {
            _reconstructor.Abandon();
            _inputFileReader.Dispose();
        }
    }
}