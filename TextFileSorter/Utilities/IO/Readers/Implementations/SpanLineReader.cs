using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Span-based implementation of <see cref="ILineReader"/> that reads lines into
    /// pooled buffers and delegates long-line reconstruction to <see cref="IChunkedLineReconstructor"/>.
    /// </summary>
    /// <remarks>
    /// The reader scans the current block for '\n'. If a full line is not contained in the current block,
    /// the remainder is forwarded to an <see cref="IChunkedLineReconstructor"/> which accumulates chunks in a pooled
    /// large buffer until the line terminator is found.
    ///
    /// Returned <see cref="ILineBuffer"/> instances are pooled; the caller is responsible for returning them to the pool
    /// via <see cref="ILineBuffer.Relinquish"/> once the line contents are no longer needed.
    /// </remarks>
    public sealed class SpanLineReader : ILineReader
    {
        private readonly char[] _buffer;
        private int _pos;

        private readonly IInputFileReader _inputFileReader;
        private readonly ILineBufferDepot _lineBufferDepot;

        private readonly IChunkedLineReconstructor _reconstructor;

        /// <summary>
        /// Initializes a new <see cref="SpanLineReader"/> instance.
        /// </summary>
        /// <param name="fileBufferChars">Size of the internal character buffer used for block reads.</param>
        /// <param name="inputFileReader">Block-oriented file reader used to fill the internal buffer.</param>
        /// <param name="lineBufferRepository">Depot/pool used to lease small line buffers for single-block lines.</param>
        /// <param name="reconstructorFactory">Factory that creates a reconstructor used for multi-block lines.</param>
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