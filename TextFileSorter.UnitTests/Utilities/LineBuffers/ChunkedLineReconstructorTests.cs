using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.Utilities.IO.Readers.Implementations;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.Utilities.LineBuffers
{
    public class ChunkedLineReconstructorTests
    {
        [Fact]
        public void AppendChunk_EmptyChunk_DoesNothing_DoesNotLease()
        {
            var pool = new CapturingPool();
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( ReadOnlySpan<char>.Empty );

            Assert.Equal( 0, pool.LeaseCalls );
            Assert.Equal( 0, pool.RelinquishCalls );
        }

        [Fact]
        public void AppendChunk_FirstChunk_LeasesBuffer_Resets_AndAppends()
        {
            var pool = new CapturingPool();
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "hello".AsSpan() );

            Assert.Equal( 1, pool.LeaseCalls );
            Assert.Equal( 0, pool.RelinquishCalls );

            Assert.NotNull( pool.LastLeased );
            Assert.True( pool.LastLeased!.ResetCalled );
            Assert.Equal( "hello", pool.LastLeased.AsSpan().ToString() );
        }

        [Fact]
        public void AppendChunk_MultipleChunks_AppendsToSameBuffer_WhenCapacitySufficient()
        {
            var pool = new CapturingPool( initialCapacity: 32 );
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "hello ".AsSpan() );
            var first = pool.LastLeased;

            sut.AppendChunk( "world".AsSpan() );
            var second = pool.LastLeased;

            Assert.Same( first, second );
            Assert.Equal( 1, pool.LeaseCalls );
            Assert.Equal( 0, pool.RelinquishCalls );
            Assert.Equal( "hello world", first!.AsSpan().ToString() );
        }

        [Fact]
        public void AppendChunk_WhenCapacityInsufficient_GrowsUsingPool_SwapsAndRelinquishesOld()
        {
            // Start with small capacity to force growth on second append.
            var pool = new CapturingPool( initialCapacity: 5 );
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "hello".AsSpan() );
            var oldBuf = pool.LastLeased!;
            Assert.Equal( 5, oldBuf.Capacity );

            // Force growth: need 5 + 6 = 11
            sut.AppendChunk( " world".AsSpan() );
            var newBuf = pool.LastLeased!;

            Assert.NotSame( oldBuf, newBuf );

            Assert.Equal( 2, pool.LeaseCalls );
            Assert.Equal( 1, pool.RelinquishCalls );
            Assert.Same( oldBuf, pool.Relinquished[ 0 ] );

            Assert.True( newBuf.ResetCalled ); // new leased buffer is reset in EnsureCapacity
            Assert.Equal( "hello world", newBuf.AsSpan().ToString() );
            Assert.True( newBuf.Capacity >= 11 );
        }

        [Fact]
        public void TryCompleteLine_WhenNoCurrent_ReturnsFalse_AndNullOut()
        {
            var pool = new CapturingPool();
            var sut = new ChunkedLineReconstructor( pool );

            var ok = sut.TryCompleteLine( "tail".AsSpan(), out var rebuilt );

            Assert.False( ok );
            Assert.Null( rebuilt );
        }

        [Fact]
        public void TryCompleteLine_AppendsTail_TrimsTrailingCR_ReturnsBuffer_AndClearsState()
        {
            var pool = new CapturingPool( initialCapacity: 64 );
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "abc".AsSpan() );

            // Tail ends with CR (like end of CRLF split where '\n' removed by caller)
            var ok = sut.TryCompleteLine( "def\r".AsSpan(), out var rebuilt );

            Assert.True( ok );
            Assert.NotNull( rebuilt );
            Assert.Equal( "abcdef", rebuilt!.AsSpan().ToString() ); // CR trimmed

            // State cleared: subsequent completion fails
            Assert.False( sut.TryCompleteLine( "x".AsSpan(), out _ ) );
        }

        [Fact]
        public void TryCompleteLine_TrimsCR_WhenCRWasInPreviousChunkAndTailEmpty()
        {
            var pool = new CapturingPool( initialCapacity: 64 );
            var sut = new ChunkedLineReconstructor( pool );

            // CR in previous chunk, newline in next chunk (handled by caller),
            // so tailBeforeNewline is empty but buffer ends with '\r'.
            sut.AppendChunk( "hello\r".AsSpan() );

            var ok = sut.TryCompleteLine( ReadOnlySpan<char>.Empty, out var rebuilt );

            Assert.True( ok );
            Assert.NotNull( rebuilt );
            Assert.Equal( "hello", rebuilt!.AsSpan().ToString() );
        }

        [Fact]
        public void TryCompleteAtEof_WhenNoCurrent_ReturnsFalse()
        {
            var pool = new CapturingPool();
            var sut = new ChunkedLineReconstructor( pool );

            var ok = sut.TryCompleteAtEof( out var line );

            Assert.False( ok );
            Assert.Null( line );
        }

        [Fact]
        public void TryCompleteAtEof_WhenCurrentExists_ReturnsIt_TrimsTrailingCR_AndClearsState()
        {
            var pool = new CapturingPool( initialCapacity: 64 );
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "last line\r".AsSpan() );

            var ok = sut.TryCompleteAtEof( out var line );

            Assert.True( ok );
            Assert.NotNull( line );
            Assert.Equal( "last line", line!.AsSpan().ToString() );

            // cleared
            Assert.False( sut.TryCompleteAtEof( out _ ) );
        }

        [Fact]
        public void Abandon_WhenInProgress_RelinquishesCurrent_AndClearsState()
        {
            var pool = new CapturingPool( initialCapacity: 64 );
            var sut = new ChunkedLineReconstructor( pool );

            sut.AppendChunk( "abc".AsSpan() );
            var cur = pool.LastLeased!;

            sut.Abandon();

            Assert.Equal( 1, pool.RelinquishCalls );
            Assert.Same( cur, pool.Relinquished[ 0 ] );

            // cleared
            Assert.False( sut.TryCompleteAtEof( out _ ) );
        }

        // ----------------- fakes -----------------

        private sealed class CapturingPool : ILargeLineBufferPool
        {
            private readonly int _initialCapacity;

            public int LeaseCalls { get; private set; }
            public int RelinquishCalls { get; private set; }

            public FakeLargeLineBuffer? LastLeased { get; private set; }
            public List<ILargeLineBuffer> Relinquished { get; } = new();

            public CapturingPool( int initialCapacity = 64 ) => _initialCapacity = initialCapacity;

            public ILargeLineBuffer Lease( int minCapacityChars )
            {
                LeaseCalls++;
                int cap = Math.Max( _initialCapacity, minCapacityChars );
                LastLeased = new FakeLargeLineBuffer( cap );
                return LastLeased;
            }

            public void Relinquish( ILargeLineBuffer buf )
            {
                RelinquishCalls++;
                Relinquished.Add( buf );
            }
        }

        private sealed class FakeLargeLineBuffer : ILargeLineBuffer
        {
            private char[] _buffer;

            public FakeLargeLineBuffer( int capacity )
            {
                _buffer = new char[ capacity ];
                Length = 0;
            }

            public int Capacity => _buffer.Length;

            public bool ResetCalled { get; private set; }

            public char[] Buffer => _buffer;

            public int Length { get; set; }

            public ReadOnlySpan<char> AsSpan() => _buffer.AsSpan( 0, Length );

            public void Reset()
            {
                ResetCalled = true;
                Length = 0;
            }

            public void Relinquish()
            {
                // Not used by reconstructor (pool handles it)
            }

            public void EnsureCapacity( int requiredChars )
            {
                if(_buffer.Length >= requiredChars) return;

                Array.Resize( ref _buffer, requiredChars );
            }

            public void Append( ReadOnlySpan<char> span )
            {
                EnsureCapacity( Length + span.Length );
                span.CopyTo( _buffer.AsSpan( Length ) );
                Length += span.Length;
            }
        }
    }
}
