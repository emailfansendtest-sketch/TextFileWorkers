
namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>
    /// Factory for creating small (fixed-size) line buffers used for short lines.
    /// </summary>
    public interface ISmallLineBufferFactory
    {
        /// <summary>
        /// Creates a small line buffer with the specified capacity.
        /// </summary>
        ILineBuffer Create( int capacityChars, ISmallLineBufferPool owner );
    }
}