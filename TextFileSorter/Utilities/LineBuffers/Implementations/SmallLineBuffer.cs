using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Lightweight line buffer implementation for short lines stored in a fixed-size char array.
    /// </summary>
    public sealed class SmallLineBuffer : ILineBuffer
    {
        private readonly ISmallLineBufferPool _pool;

        public char[] Buffer { get; }
        public int Length { get; set; }

        public SmallLineBuffer( ISmallLineBufferPool pool, int capacityChars )
        {
            _pool = pool;
            Buffer = new char[ Math.Max( 1, capacityChars ) ];
        }

        public ReadOnlySpan<char> AsSpan() 
            => Buffer.AsSpan( 0, Length );
        
        public void Reset() 
            => Length = 0;

        public void Relinquish()
            => _pool.Relinquish( this );
    }
}
