
namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>
    /// Factory for creating new large line buffers.
    /// </summary>
    public interface ILargeLineBufferFactory
    {
        /// <summary>
        /// Creates a large line buffer with at least the requested capacity.
        /// </summary>
        ILargeLineBuffer Create( int capacityChars, ILargeLineBufferPool owner );
    }
}