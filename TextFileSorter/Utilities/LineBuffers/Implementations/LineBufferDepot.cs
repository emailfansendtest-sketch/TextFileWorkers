using Microsoft.Extensions.Options;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// The implementation of the central depot - small/large buffer selector.
    /// </summary>
    public class LineBufferDepot : ILineBufferDepot
    {
        private readonly int _shortLineCapacity;

        private readonly ISmallLineBufferPool _smallPool;
        private readonly ILargeLineBufferPool _largePool;

        public LineBufferDepot(
            IOptions<SorterOptions> options,
            ISmallLineBufferPool smallPool,
            ILargeLineBufferPool largePool
            )
        {
            _shortLineCapacity = options.Value.ShortLineCapacityChars;
            _smallPool = smallPool;
            _largePool = largePool;
        }

        public ILineBuffer Lease( ReadOnlySpan<char> lineSpan )
        {
            ILineBuffer lineBuffer;
            if(lineSpan.Length <= _shortLineCapacity)
            {
                lineBuffer = _smallPool.Lease();
            }
            else
            {
                lineBuffer = _largePool.Lease( lineSpan.Length );
            }

            lineBuffer.Reset();
            lineSpan.CopyTo( lineBuffer.Buffer );
            lineBuffer.Length = lineSpan.Length;
            return lineBuffer;
        }
    }
}