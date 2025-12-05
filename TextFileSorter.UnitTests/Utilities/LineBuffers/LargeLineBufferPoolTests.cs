using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.Utilities.LineBuffers.Implementations;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.Utilities.LineBuffers
{
    public class LargeLineBufferPoolTests
    {
        [Fact]
        public void Lease_WhenRequestedBelowMinBucket_ClampsToMinBucketPowerOfTwo()
        {
            // Short=8 => minBucketChars = 16 => minExp=4 => capacity = 1<<4 = 16
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var factory = new SpyLargeLineBufferFactory();
            var pool = new LargeLineBufferPool( options, factory );

            var buf = pool.Lease( 1 );

            Assert.Equal( 16, buf.Capacity );
            Assert.Equal( 1, factory.CreateCalls );
            Assert.Equal( 16, factory.CreatedCapacities[ 0 ] );
        }

        [Fact]
        public void Relinquish_ResetsLength_And_LeaseReusesFromBucket()
        {
            // Arrange
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,   // min bucket 16
                MaxRetainedLongLineChars = 64 // max bucket 64
            } );

            var factory = new SpyLargeLineBufferFactory();
            var pool = new LargeLineBufferPool( options, factory );

            // Request 20 => Log2Ceil(20)=5 => bucket cap 32
            var buf1 = pool.Lease( 20 );
            Assert.Equal( 32, buf1.Capacity );

            buf1.Length = 7;
            pool.Relinquish( buf1 );

            // Assert reset
            Assert.Equal( 0, buf1.Length );

            // Lease 17 => neededExp=5 => should take the 32-capacity buffer we just returned
            var buf2 = pool.Lease( 17 );

            Assert.Same( buf1, buf2 );
            Assert.Equal( 1, factory.CreateCalls );
        }

        [Fact]
        public void Relinquish_BufferAboveMaxRetention_IsDropped_NotReused()
        {
            // maxRetained=64 => maxExp=6. Request 65 => neededExp=7 => Create(65) path.
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var factory = new SpyLargeLineBufferFactory();
            var pool = new LargeLineBufferPool( options, factory );

            var buf1 = pool.Lease( 65 );
            Assert.Equal( 65, buf1.Capacity );

            pool.Relinquish( buf1 ); // should be dropped (exp > maxExp)

            var buf2 = pool.Lease( 65 );

            Assert.NotSame( buf1, buf2 );
            Assert.Equal( 2, factory.CreateCalls );
            Assert.Equal( new[] { 65, 65 }, factory.CreatedCapacities.ToArray() );
        }

        private sealed class SpyLargeLineBufferFactory : ILargeLineBufferFactory
        {
            public int CreateCalls { get; private set; }
            public List<int> CreatedCapacities { get; } = new();

            public ILargeLineBuffer Create( int capacityChars, ILargeLineBufferPool owner )
            {
                CreateCalls++;
                CreatedCapacities.Add( capacityChars );
                return new SpyLargeLineBuffer( capacityChars );
            }
        }
    }
}
