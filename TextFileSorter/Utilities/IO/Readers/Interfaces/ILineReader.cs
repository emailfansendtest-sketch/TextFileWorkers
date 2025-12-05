using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Interfaces
{
    /// <summary>
    /// High-level line reader that returns pooled line buffers one by one.
    /// </summary>
    public interface ILineReader : IDisposable
    {
        /// <summary>
        /// Attempts to read the next line. On success, returns <c>true</c> and a non-null line buffer.
        /// The caller is responsible for relinquishing the buffer when done.
        /// </summary>
        bool TryReadLine( out ILineBuffer? line );
    }
}
