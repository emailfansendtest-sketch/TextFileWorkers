#nullable enable
using System;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.LineBuffers
{
    public sealed class TestLargeLineBuffer : ILargeLineBuffer
    {
        private char[] _buf;

        public TestLargeLineBuffer( string input )
        {
            _buf = new char[ Math.Max( 1, input.Length ) ];
            input.CopyTo( _buf.AsSpan() );
            Length = input.Length;
        }

        public TestLargeLineBuffer( int capacityChars )
        {
            _buf = new char[ Math.Max( 1, capacityChars ) ];
            Length = 0;
        }

        public char[] Buffer => _buf;
        public int Length { get; set; }
        public int Capacity => _buf.Length;

        public ReadOnlySpan<char> AsSpan() => _buf.AsSpan( 0, Length );

        public void Reset() => Length = 0;

        public void EnsureCapacity( int requiredChars )
        {
            if(requiredChars <= _buf.Length) return;
            Array.Resize( ref _buf, requiredChars );
        }

        public void Append( ReadOnlySpan<char> span )
        {
            EnsureCapacity( Length + span.Length );
            span.CopyTo( _buf.AsSpan( Length ) );
            Length += span.Length;
        }

        public void Relinquish() { /* pool-owned in real impl */ }
    }
}
