using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Line buffer backed by a resizable char array, suitable for very long lines.
    /// Instances are returned to <see cref="ILargeLineBufferPool"/>.
    /// </summary>
    public sealed class LargeLineBuffer : ILargeLineBuffer
    {
        private readonly ILargeLineBufferPool _pool;
        private char[] _buffer;
        public int Length { get; set; }

        public LargeLineBuffer( ILargeLineBufferPool pool, int capacityChars )
        {
            _pool = pool;
            _buffer = new char[ Math.Max( 1, capacityChars ) ];
            Length = 0;
        }

        public char[] Buffer 
            => _buffer;

        public int Capacity => 
            _buffer.Length;

        public ReadOnlySpan<char> AsSpan() 
            => _buffer.AsSpan( 0, Length );

        public void Reset() 
            => Length = 0;

        public void Append( ReadOnlySpan<char> span )
        {
            EnsureCapacity( Length + span.Length );
            span.CopyTo( _buffer.AsSpan( Length ) );
            Length += span.Length;
        }

        public void EnsureCapacity( int requiredChars )
        {
            if(requiredChars <= _buffer.Length) return;
            int newCap = Math.Max( requiredChars, _buffer.Length * 2 );
            Array.Resize( ref _buffer, newCap );
        }

        public void Relinquish()
            => _pool.Relinquish(this);
    }
}