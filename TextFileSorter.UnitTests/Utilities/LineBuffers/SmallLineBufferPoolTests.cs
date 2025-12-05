
#nullable enable
using TextFileSorter.Utilities.LineBuffers.Implementations;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using Microsoft.Extensions.Options;
using Xunit;

namespace TextFileSorter.UnitTests.Utilities.LineBuffers
{
    public class SmallLineBufferPoolTests
    {
        [Fact]
        public void Lease_WhenBagEmpty_UsesFactoryWithShortLineCapacity()
        {
            // Arrange
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var factory = new SpySmallLineBufferFactory();
            var pool = new SmallLineBufferPool( options, factory );

            // Act
            var buf = pool.Lease();

            // Assert
            Assert.NotNull( buf );
            Assert.Equal( 1, factory.CreateCalls );
            Assert.Equal( 8, factory.LastCapacityChars );
            Assert.Same( pool, factory.LastOwner );
        }

        [Fact]
        public void Relinquish_ResetsAndAllowsReuse()
        {
            // Arrange
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var factory = new SpySmallLineBufferFactory();
            var pool = new SmallLineBufferPool( options, factory );

            var buf1 = pool.Lease();
            buf1.Length = 123; // dirty state

            // Act
            pool.Relinquish( buf1 );

            // Assert reset happened
            Assert.Equal( 0, buf1.Length );

            // Act: re-lease
            var buf2 = pool.Lease();

            // Assert: same instance reused, no new creates
            Assert.Same( buf1, buf2 );
            Assert.Equal( 1, factory.CreateCalls );
        }

        [Fact]
        public void Relinquish_Null_DoesNotThrow()
        {
            // Arrange
            var options = Options.Create( new SorterOptions
            {
                TempDirectory = "temp",
                ShortLineCapacityChars = 8,
                MaxRetainedLongLineChars = 64
            } );

            var factory = new SpySmallLineBufferFactory();
            var pool = new SmallLineBufferPool( options, factory );

            // Act + Assert
            pool.Relinquish( null! ); // implementation explicitly checks for null
        }

        private sealed class SpySmallLineBufferFactory : ISmallLineBufferFactory
        {
            public int CreateCalls { get; private set; }
            public int LastCapacityChars { get; private set; }
            public ISmallLineBufferPool? LastOwner { get; private set; }

            public ILineBuffer Create( int capacityChars, ISmallLineBufferPool owner )
            {
                CreateCalls++;
                LastCapacityChars = capacityChars;
                LastOwner = owner;
                return new SpyLineBuffer( capacityChars );
            }
        }
    }



    // Shared spies
    internal sealed class SpyLineBuffer : ILineBuffer
    {
        public char[] Buffer { get; }
        public int Length { get; set; }
        public int ResetCalls { get; private set; }

        public SpyLineBuffer( int capacity )
        {
            Buffer = new char[ Math.Max( 1, capacity ) ];
        }

        public ReadOnlySpan<char> AsSpan() => Buffer.AsSpan( 0, Length );

        public void Reset()
        {
            ResetCalls++;
            Length = 0;
        }

        public void Relinquish() { }
    }

    internal sealed class SpyLargeLineBuffer : ILargeLineBuffer
    {
        private char[] _buffer;

        public int Length { get; set; }
        public int ResetCalls { get; private set; }

        public SpyLargeLineBuffer( int capacity )
        {
            _buffer = new char[ Math.Max( 1, capacity ) ];
            Length = 0;
        }

        public char[] Buffer => _buffer;
        public int Capacity => _buffer.Length;

        public ReadOnlySpan<char> AsSpan() => _buffer.AsSpan( 0, Length );

        public void Reset()
        {
            ResetCalls++;
            Length = 0;
        }

        public void EnsureCapacity( int requiredChars )
        {
            if(requiredChars <= _buffer.Length) return;
            Array.Resize( ref _buffer, requiredChars );
        }

        public void Append( ReadOnlySpan<char> span )
        {
            EnsureCapacity( Length + span.Length );
            span.CopyTo( _buffer.AsSpan( Length ) );
            Length += span.Length;
        }

        public void Relinquish() { }
    }
}
