
namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>
    /// Central depot that decides whether a line should use a small or large buffer
    /// and routes relinquished buffers back to the appropriate pool.
    /// </summary>
    public interface ILineBufferDepot
    {
        /// <summary>
        /// Leases a buffer and copies the given line into it.
        /// Implementations typically choose small vs large buffers based on line length.
        /// </summary>
        ILineBuffer Lease( ReadOnlySpan<char> lineSpan );
    }
}