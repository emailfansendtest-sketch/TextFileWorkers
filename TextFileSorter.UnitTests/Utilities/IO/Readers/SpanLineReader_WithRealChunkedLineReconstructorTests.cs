using TextFileSorter.UnitTests.TestDoubles.Factories;
using TextFileSorter.UnitTests.TestDoubles.IO;
using TextFileSorter.UnitTests.TestDoubles.LineBuffers;
using TextFileSorter.Utilities.IO.Readers.Implementations;   // SpanLineReader
using TextFileSorter.Utilities.IO.Readers.Interfaces;        // IInputFileReader, ILineReader, ILineBufferDepot
using TextFileSorter.Utilities.LineBuffers.Interfaces;       // IChunkedLineReconstructorFactory, ILargeLineBufferPool, ILargeLineBuffer, ILineBuffer
using Xunit;

namespace TextFileSorter.UnitTests.Utilities.IO.Readers
{
    public sealed class SpanLineReader_WithRealChunkedLineReconstructorTests
    {
        [Fact]
        public void TryReadLine_LongLineSplitAcrossBuffers_UsesRealReconstructorAndPool_NotDepot()
        {
            // buffer=4 => "hell" + "o wo" + "rld\n"
            var input = new InMemoryInputFileReader( "hello world\n" );
            var depot = new CapturingLineBufferDepot();
            var pool = new TrackingLargeLineBufferPool();
            var reconstructorFactory = new SingleReconstructorFactory( new ChunkedLineReconstructor( pool ) );
            {
                using var reader = new SpanLineReader(
                    fileBufferChars: 4,
                    inputFileReader: input,
                    lineBufferRepository: depot,
                    reconstructorFactory: reconstructorFactory );

                Assert.True( reader.TryReadLine( out var line ) );
                Assert.Equal( "hello world", line!.AsSpan().ToString() );
                line.Relinquish();

                Assert.False( reader.TryReadLine( out _ ) );

                // Long line => depot should never be used.
                Assert.Empty( depot.LeasedLines );

                // Real reconstructor should pool-grow:
                // Lease(4) for first chunk, then Lease(8) on second chunk, then Lease(11) when completing with tail "rld".
                Assert.Equal( 3, pool.LeaseCalls );
                Assert.Equal( 2, pool.RelinquishCalls );
                Assert.True( pool.LeasedCapacities.SequenceEqual( new[] { 4, 8, 11 } ) );
            }
            Assert.True( input.Disposed );
        }

        [Fact]
        public void TryReadLine_CrlfAcrossBoundary_IsTrimmedByRealReconstructor()
        {
            // buffer=3 => "abc" + "\r\n"
            var input = new InMemoryInputFileReader( "abc\r\n" );
            var depot = new CapturingLineBufferDepot();
            var pool = new TrackingLargeLineBufferPool();
            var reconstructorFactory = new SingleReconstructorFactory( new ChunkedLineReconstructor( pool ) );

            using var reader = new SpanLineReader(
                fileBufferChars: 3,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: reconstructorFactory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "abc", line!.AsSpan().ToString() ); // CR trimmed even though split across buffers
            line.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines );

            // Lease(3) for "abc", then completing with "\r" requires 4 => Lease(4) and Relinquish(old)
            Assert.Equal( 2, pool.LeaseCalls );
            Assert.Equal( 1, pool.RelinquishCalls );
            Assert.True( pool.LeasedCapacities.SequenceEqual( new[] { 3, 4 } ) );
        }

        [Fact]
        public void TryReadLine_Eof_UnterminatedLongLine_ReturnsFromRealReconstructor()
        {
            // buffer=4 => "abcd" + "e" + EOF (no '\n')
            var input = new InMemoryInputFileReader( "abcde" );
            var depot = new CapturingLineBufferDepot();
            var pool = new TrackingLargeLineBufferPool();
            var reconstructorFactory = new SingleReconstructorFactory( new ChunkedLineReconstructor( pool ) );

            using var reader = new SpanLineReader(
                fileBufferChars: 4,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: reconstructorFactory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "abcde", line!.AsSpan().ToString() );
            line.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines );

            // Lease(4) for "abcd", then append "e" needs 5 => Lease(5) and Relinquish(old)
            Assert.Equal( 2, pool.LeaseCalls );
            Assert.Equal( 1, pool.RelinquishCalls );
            Assert.True( pool.LeasedCapacities.SequenceEqual( new[] { 4, 5 } ) );
        }

        [Fact]
        public void TryReadLine_ShortLine_UsesDepot_DoesNotTouchPool_AndTrimsCrInline()
        {
            var input = new InMemoryInputFileReader( "a\r\nb\n" );
            var depot = new CapturingLineBufferDepot();
            var pool = new TrackingLargeLineBufferPool();
            var reconstructorFactory = new SingleReconstructorFactory( new ChunkedLineReconstructor( pool ) );

            using var reader = new SpanLineReader(
                fileBufferChars: 64,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: reconstructorFactory );

            Assert.True( reader.TryReadLine( out var l1 ) );
            Assert.Equal( "a", l1!.AsSpan().ToString() );
            l1.Relinquish();

            Assert.True( reader.TryReadLine( out var l2 ) );
            Assert.Equal( "b", l2!.AsSpan().ToString() );
            l2.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Equal( new[] { "a", "b" }, depot.LeasedLines );

            // Since every line contained '\n' within the filled buffer, reconstructor never got any AppendChunk => no pool usage.
            Assert.Equal( 0, pool.LeaseCalls );
            Assert.Equal( 0, pool.RelinquishCalls );
        }

        [Fact]
        public void Dispose_AbandonsRealReconstructor_AndReturnsInProgressBufferToPool_WhenFillThrowsMidLine()
        {
            // Arrange: first fill returns "abcd" (no '\n'), second Fill throws.
            var input = new ThrowOnSecondFillInputFileReader( "abcd" );
            var depot = new CapturingLineBufferDepot();
            var pool = new TrackingLargeLineBufferPool();
            var reconstructorFactory = new SingleReconstructorFactory( new ChunkedLineReconstructor( pool ) );

            var reader = new SpanLineReader(
                fileBufferChars: 4,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: reconstructorFactory );

            // Act: first chunk appended into reconstructor, then Fill throws on next loop.
            Assert.Throws<InvalidOperationException>( () => reader.TryReadLine( out _ ) );

            // Dispose should abandon in-progress line and return buffer to pool.
            reader.Dispose();

            Assert.True( input.Disposed );

            Assert.Equal( 1, pool.LeaseCalls );
            Assert.Equal( 1, pool.RelinquishCalls );
            Assert.Single( pool.RelinquishedBuffers );
        }

        // ------------------ fakes ------------------

        private sealed class ThrowOnSecondFillInputFileReader : IInputFileReader
        {
            private readonly string _firstChunk;
            private int _fillCount;

            public int Length { get; private set; }
            public bool Disposed { get; private set; }

            public ThrowOnSecondFillInputFileReader( string firstChunkNoNewline )
                => _firstChunk = firstChunkNoNewline;

            public bool Fill( char[] buffer )
            {
                if(Disposed) throw new ObjectDisposedException( nameof( ThrowOnSecondFillInputFileReader ) );

                _fillCount++;
                if(_fillCount == 1)
                {
                    _firstChunk.AsSpan().CopyTo( buffer );
                    Length = _firstChunk.Length;
                    return true;
                }

                throw new InvalidOperationException( "Simulated Fill failure" );
            }

            public void Dispose() => Disposed = true;
        }

        private sealed class TrackingLargeLineBufferPool : ILargeLineBufferPool
        {
            public int LeaseCalls { get; private set; }
            public int RelinquishCalls { get; private set; }

            public List<int> LeasedCapacities { get; } = new();
            public List<ILargeLineBuffer> RelinquishedBuffers { get; } = new();

            public ILargeLineBuffer Lease( int minCapacityChars )
            {
                LeaseCalls++;
                LeasedCapacities.Add( minCapacityChars );
                return new TrackingLargeLineBuffer( minCapacityChars );
            }

            public void Relinquish( ILargeLineBuffer buf )
            {
                RelinquishCalls++;
                RelinquishedBuffers.Add( buf );
            }
        }

        private sealed class TrackingLargeLineBuffer : ILargeLineBuffer
        {
            private char[] _buf;

            public TrackingLargeLineBuffer( int capacity )
            {
                _buf = new char[ capacity ];
                Length = 0;
            }

            public int Capacity => _buf.Length;

            public char[] Buffer => _buf;

            public int Length { get; set; }

            public ReadOnlySpan<char> AsSpan() => _buf.AsSpan( 0, Length );

            public void Reset() => Length = 0;

            public void EnsureCapacity( int requiredChars )
            {
                if(_buf.Length >= requiredChars) return;
                Array.Resize( ref _buf, requiredChars );
            }

            public void Append( ReadOnlySpan<char> span )
            {
                EnsureCapacity( Length + span.Length );
                span.CopyTo( _buf.AsSpan( Length ) );
                Length += span.Length;
            }

            public void Relinquish()
            {
                // Not used by SpanLineReader/ChunkedLineReconstructor directly in these tests.
            }
        }
    }
}
