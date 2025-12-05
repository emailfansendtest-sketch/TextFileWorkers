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
    public class LineBufferDepotTests
    {
        [Fact]
        public void Lease_ShortLine_UsesSmallPool_AndCopiesContent()
        {
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var smallBuf = new SpyLineBuffer( capacity: 8 ) { Length = 5 };
            var smallPool = new StubSmallPool( () => smallBuf );
            var largePool = new StubLargePool( _ => new SpyLargeLineBuffer( capacity: 32 ) );

            var depot = new LineBufferDepot( options, smallPool, largePool );

            var span = "abc".AsSpan();

            var leased = depot.Lease( span );

            Assert.Equal( 1, smallPool.LeaseCalls );
            Assert.Equal( 0, largePool.LeaseCalls );

            // Reset called
            Assert.Equal( 1, smallBuf.ResetCalls );

            // Copied & length set
            Assert.Equal( 3, leased.Length );
            Assert.Equal( "abc", new string( leased.Buffer, 0, leased.Length ) );
        }

        [Fact]
        public void Lease_LongLine_UsesLargePoolWithExactRequestedLength_AndCopiesContent()
        {
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var smallPool = new StubSmallPool( () => new SpyLineBuffer( capacity: 8 ) );
            var largeBuf = new SpyLargeLineBuffer( capacity: 16 );
            var largePool = new StubLargePool( min =>
            {
                // ensure buffer is large enough for copy
                largeBuf.EnsureCapacity( min );
                return largeBuf;
            } );

            var depot = new LineBufferDepot( options, smallPool, largePool );

            var text = "123456789"; // len 9 > 8 => large pool
            var leased = depot.Lease( text.AsSpan() );

            Assert.Equal( 0, smallPool.LeaseCalls );
            Assert.Equal( 1, largePool.LeaseCalls );
            Assert.Equal( 9, largePool.LastMinCapacityChars );

            Assert.Equal( 9, leased.Length );
            Assert.Equal( text, new string( leased.Buffer, 0, leased.Length ) );
            Assert.Equal( 1, largeBuf.ResetCalls );
        }

        [Fact]
        public void Lease_EmptyLine_UsesSmallPool_SetsLengthZero()
        {
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var smallBuf = new SpyLineBuffer( capacity: 8 ) { Length = 4 };
            var smallPool = new StubSmallPool( () => smallBuf );
            var largePool = new StubLargePool( _ => new SpyLargeLineBuffer( capacity: 16 ) );

            var depot = new LineBufferDepot( options, smallPool, largePool );

            var leased = depot.Lease( ReadOnlySpan<char>.Empty );

            Assert.Equal( 1, smallPool.LeaseCalls );
            Assert.Equal( 0, largePool.LeaseCalls );
            Assert.Equal( 0, leased.Length );
            Assert.Equal( 1, smallBuf.ResetCalls );
        }

        private sealed class StubSmallPool : ISmallLineBufferPool
        {
            private readonly Func<ILineBuffer> _lease;
            public int LeaseCalls { get; private set; }

            public StubSmallPool( Func<ILineBuffer> lease ) => _lease = lease;

            public ILineBuffer Lease()
            {
                LeaseCalls++;
                return _lease();
            }

            public void Relinquish( ILineBuffer line ) { }
        }

        private sealed class StubLargePool : ILargeLineBufferPool
        {
            private readonly Func<int, ILargeLineBuffer> _lease;
            public int LeaseCalls { get; private set; }
            public int LastMinCapacityChars { get; private set; }

            public StubLargePool( Func<int, ILargeLineBuffer> lease ) => _lease = lease;

            public ILargeLineBuffer Lease( int minCapacityChars )
            {
                LeaseCalls++;
                LastMinCapacityChars = minCapacityChars;
                return _lease( minCapacityChars );
            }

            public void Relinquish( ILargeLineBuffer buf ) { }
        }
    }
}
