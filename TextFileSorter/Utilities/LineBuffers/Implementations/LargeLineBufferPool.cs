using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Numerics;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Size-aware pool for <see cref="ILargeLineBuffer"/> instances.
    /// Tracks buckets by capacity to avoid excessive allocations.
    /// </summary>
    public sealed class LargeLineBufferPool : ILargeLineBufferPool
    {
        private readonly ILargeLineBufferFactory _largeLineBufferFactory;
        private readonly int _minExp;
        private readonly int _maxExp;
        private readonly ConcurrentBag<ILargeLineBuffer>[] _buckets;

        private int _createdObjects;
        private long _createdChars;

        public LargeLineBufferPool( IOptions<SorterOptions> options, ILargeLineBufferFactory largeLineBufferFactory )
        {
            _largeLineBufferFactory = largeLineBufferFactory;

            var optionsValue = options.Value;
            int minBucketChars = Math.Max( 1, optionsValue.ShortLineCapacityChars * 2 );
            int maxBucketChars = Math.Max( minBucketChars, optionsValue.MaxRetainedLongLineChars );

            _minExp = Log2Ceil( (uint)minBucketChars );
            _maxExp = Log2Ceil( (uint)maxBucketChars );

            int bucketCount = _maxExp - _minExp + 1;
            _buckets = new ConcurrentBag<ILargeLineBuffer>[ bucketCount ];
            for(int i = 0; i < bucketCount; i++)
                _buckets[ i ] = new ConcurrentBag<ILargeLineBuffer>();
        }

        public ILargeLineBuffer Lease( int minCapacityChars )
        {
            minCapacityChars = Math.Max( 1, minCapacityChars );
            int neededExp = Log2Ceil( (uint)minCapacityChars );

			if(neededExp < _minExp)
			{
				neededExp = _minExp;
			}

			if(neededExp > _maxExp)
            {
                return Create( minCapacityChars );
            }

            int startBucket = neededExp - _minExp;

            for(int i = startBucket; i < _buckets.Length; i++)
            {
                if(_buckets[ i ].TryTake( out var buf ))
                {
                    return buf;
                }
            }

            int bucketCap = 1 << neededExp;
            return Create( bucketCap );
        }

        public void Relinquish( ILargeLineBuffer buf )
        {
            buf.Reset();

            int exp = Log2Ceil( (uint)buf.Capacity );

            if(exp > _maxExp)
            {
                // Drop it (don’t keep extremely huge buffers around)
                return;
            }

            if(exp < _minExp) exp = _minExp;

            _buckets[ exp - _minExp ].Add( buf );
        }

        private ILargeLineBuffer Create( int capacityChars )
        {
            Interlocked.Increment( ref _createdObjects );
            Interlocked.Add( ref _createdChars, capacityChars );
            return _largeLineBufferFactory.Create( capacityChars, this );
        }

        private static int Log2Ceil( uint x )
        {
            if(x <= 1) return 0;
            uint p = BitOperations.RoundUpToPowerOf2( x );
            return BitOperations.Log2( p );
        }
    }
}
