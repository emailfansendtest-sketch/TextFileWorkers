using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Factory that creates cursors over sorted run files for the merge phase.
    /// </summary>
    internal class SortedEntityCursorFactory : ISortedEntityCursorFactory
    {
        private readonly ILineReaderFactory _readerFactory;
        private readonly ILineContentExtractor _extractor;

        public SortedEntityCursorFactory( ILineReaderFactory readerFactory, 
            ILineContentExtractor extractor)
        {
            _readerFactory = readerFactory;
            _extractor = extractor;
        }

        public ISortedEntityCursor Create( string filePath )
        {
            var reader = _readerFactory.Create( filePath );

            return new SortedEntityCursor( reader, _extractor );
        }
    }
}
