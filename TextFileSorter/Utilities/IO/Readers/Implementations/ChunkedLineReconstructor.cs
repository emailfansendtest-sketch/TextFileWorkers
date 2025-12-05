using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Reconstructs logical lines that span multiple char blocks, using a pooled
    /// <see cref="ILargeLineBuffer"/> to accumulate chunks.
    /// </summary>
    public sealed class ChunkedLineReconstructor : IChunkedLineReconstructor
    {
        private readonly ILargeLineBufferPool _pool;

        private ILargeLineBuffer? _current;

        public ChunkedLineReconstructor( ILargeLineBufferPool pool )
        {
            _pool = pool;
        }

        /// <summary>Append a buffer chunk that contains no '\n'.</summary>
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

        /// <summary>
        /// Complete the current line by appending the part before '\n' from the last chunk.
        /// Returns the reconstructed line buffer and clears the internal state.
        /// </summary>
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

        /// <summary>
        /// If EOF happens while a line is being assembled (no trailing '\n'), this returns it.
        /// </summary>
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

        /// <summary>Abandon any in-progress line and return the buffer to the pool.</summary>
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