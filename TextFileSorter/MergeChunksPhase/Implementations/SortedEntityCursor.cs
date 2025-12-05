using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Cursor over a single sorted run file, exposing the current key and the ability to advance.
    /// </summary>
    internal class SortedEntityCursor : ISortedEntityCursor
    {
        private readonly ILineReader _reader;
        private readonly ILineContentExtractor _extractor;

        private ILineBuffer? _currentLine;

        public SortedEntityCursor( ILineReader reader, ILineContentExtractor extractor )
        {
            _reader = reader;
            _extractor = extractor;
        }

        public MergeKey CurrentKey { get; private set; }

        public bool MoveNext()
        {
            if(_currentLine != null)
            {
                _currentLine.Relinquish( );
                _currentLine = null;
            }

            if(!_reader.TryReadLine( out var line ))
                return false;

            _currentLine = line!;
            var span = _currentLine.AsSpan();

            _extractor.Extract( span, out var number, out var textStart, out var textLen );
            CurrentKey = new MergeKey( _currentLine, textStart, textLen, number );
            return true;
        }

        public void Dispose()
        {
            if(_currentLine != null)
            {
                _currentLine.Relinquish();
                _currentLine = null;
            }
            _reader.Dispose();
        }
    }
}
