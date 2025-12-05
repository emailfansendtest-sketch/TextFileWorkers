using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Interfaces
{
    /// <summary>
    /// Reconstructs a logical line that spans multiple read buffers by appending chunks
    /// and then completing the line when the terminating newline is found.
    /// </summary>
    public interface IChunkedLineReconstructor
    {
        /// <summary>Appends a chunk that does not contain a newline.</summary>
        void AppendChunk( ReadOnlySpan<char> chunk );

        /// <summary>
        /// Attempts to complete the current line when the final fragment before '\n' is available.
        /// </summary>
        bool TryCompleteLine( ReadOnlySpan<char> tailBeforeNewline, out ILargeLineBuffer? rebuilt );

        /// <summary>
        /// Attempts to complete a line when EOF is reached without a trailing newline.
        /// </summary>
        bool TryCompleteAtEof( out ILargeLineBuffer? line );

        /// <summary>
        /// Abandons any partial line and returns its buffer to the pool.
        /// </summary>
        void Abandon();
    }
}
