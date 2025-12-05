using Common.Memory;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Default implementation of <see cref="IRecordFactory"/> based on <see cref="ILineContentExtractor"/>.
    /// </summary>
    internal class RecordFactory : IRecordFactory
    {
        private readonly ILineContentExtractor _lineContentExtractor;
        private readonly IMemoryBufferPool _recordBufferPool;

        public RecordFactory( ILineContentExtractor lineContentExtractor, IMemoryBufferPool recordBufferPool )
        {
            _lineContentExtractor = lineContentExtractor;
            _recordBufferPool = recordBufferPool;
        }

        public Record Create( ILineBuffer lineBuffer )
        {
            var span = lineBuffer.AsSpan();

            _lineContentExtractor.Extract( span, out var number, out var textStart, out var textLength );

            char[] leasedBuffer = _recordBufferPool.Lease( textLength );

            span.Slice( textStart, textLength ).CopyTo( leasedBuffer.AsSpan() );

            return new Record
            {
                Number = number,
                TextBuffer = leasedBuffer,
                TextLength = textLength
            };
        }
    }
}
