using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Pool for <see cref="SmallLineBuffer"/> instances.
    /// </summary>
    public class SmallLineBufferPool : ISmallLineBufferPool
    {
        private readonly ISmallLineBufferFactory _smallLineBufferFactory;
        private readonly ConcurrentBag<ILineBuffer> _bag = new();
        private readonly int _capacityChars;

        public SmallLineBufferPool( IOptions<SorterOptions> options, ISmallLineBufferFactory smallLineBufferFactory ) 
        {
            _capacityChars = options.Value.ShortLineCapacityChars;
            _smallLineBufferFactory = smallLineBufferFactory;
        }

        public ILineBuffer Lease() => 
            _bag.TryTake( out var line ) ? line : _smallLineBufferFactory.Create( _capacityChars, this );

        public void Relinquish( ILineBuffer line )
        {
            if(line is null)
            {
                return;
            }

            line.Reset();
            _bag.Add( line );
        }
    }
}
