using System.Buffers;

namespace Common.Memory
{
    /// <summary>
    /// Concrete pool that rents text buffers from <see cref="ArrayPool{T}"/>,
    /// enforcing a maximum size that will be returned to the pool.
    /// </summary>
    public class MemoryBufferPool : IMemoryBufferPool
    {
        private readonly int _maxPooledTextChars;

		public MemoryBufferPool( int maxPooledTextChars )
        {
			_maxPooledTextChars = maxPooledTextChars;
        }

        /// <summary>
        /// Rents the text buffer from the pool.
        /// </summary>
        public char[] Lease( int textLength )
        {
            return SharedPool.Rent( textLength );
        }

        /// <summary>
        /// Releases the text buffer back to the pool.
        /// </summary>
        public void Relinquish( char[] leased )
        {
            if( leased.Length <= _maxPooledTextChars )
            {
                SharedPool.Return( leased );
            }
        }

        private static readonly ArrayPool<char> SharedPool = ArrayPool<char>.Shared;
    }
}
