using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Reconstructs logical lines that span multiple input blocks.
    /// </summary>
    /// <remarks>
    /// This type accumulates character chunks in a pooled <see cref="ILargeLineBuffer"/> until a newline is found.
    /// It also trims a trailing '\r' to support CRLF, including the case where '\r' appears at the end of one block
    /// and '\n' appears at the beginning of the next block.
    ///
    /// When a line is completed, the pooled buffer is returned to the caller; the caller must eventually return it
    /// to the pool via <see cref="ILineBuffer.Relinquish"/>.
    /// </remarks>
    public sealed class ChunkedLineReconstructor : IChunkedLineReconstructor
    {
        private readonly ILargeLineBufferPool _pool;

        private ILargeLineBuffer? _current;

        /// <summary>
        /// Initializes a new <see cref="ChunkedLineReconstructor"/> instance.
        /// </summary>
        /// <param name="pool">Pool used to lease and return large line buffers.</param>
        public ChunkedLineReconstructor( ILargeLineBufferPool pool )
        {
            _pool = pool;
        }

        public void AppendChunk( ReadOnlySpan<char> chunk )
        {
            if(chunk.Length == 0) return;

            if(_current == null)
            {
                _current = _pool.Lease( chunk.Length );
                _current.Reset();
            }
            else
            {
                EnsureCapacity( _current.Length + chunk.Length );
            }

            _current.Append( chunk );
        }

        public bool TryCompleteLine( ReadOnlySpan<char> tailBeforeNewline, out ILargeLineBuffer? rebuilt )
        {
            if(_current == null)
            {
                rebuilt = null;
                return false;
            }

            if(tailBeforeNewline.Length > 0)
            {
                EnsureCapacity( _current.Length + tailBeforeNewline.Length );
                _current.Append( tailBeforeNewline );
            }

            TrimTrailingCR( _current );

            rebuilt = _current;
            _current = null;
            return true;
        }

        public bool TryCompleteAtEof( out ILargeLineBuffer? line )
        {
            if(_current == null)
            {
                line = null;
                return false;
            }

            TrimTrailingCR( _current );

            line = _current;
            _current = null;
            return true;
        }

        public void Abandon()
        {
            if(_current != null)
            {
                _pool.Relinquish( _current );
                _current = null;
            }
        }

        private void EnsureCapacity( int requiredChars )
        {
            var cur = _current!;
            if(cur.Capacity >= requiredChars) return;

            // Pool-based growth (swap to a bigger pooled buffer, copy, relinquish old)
            var bigger = _pool.Lease( requiredChars );
            bigger.Reset();

            var curSpan = cur.AsSpan();
            bigger.EnsureCapacity( curSpan.Length );
            curSpan.CopyTo( bigger.Buffer );
            bigger.Length = curSpan.Length;

            _pool.Relinquish( cur );
            _current = bigger;
        }

        private static void TrimTrailingCR( ILargeLineBuffer ll )
        {
            // Handles CRLF even when '\r' was in a previous chunk and '\n' in the next.
            var span = ll.AsSpan();
            if(span.Length > 0 && span[ ^1 ] == '\r')
            {
                ll.Length = ll.Length - 1;
            }
        }
    }
}