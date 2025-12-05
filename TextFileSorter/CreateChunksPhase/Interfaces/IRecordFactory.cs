using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.CreateChunksPhase.Interfaces
{
    /// <summary>
    /// Creates <see cref="Record"/> instances from line buffers produced by the reader.
    /// Responsible for parsing and allocating the text buffer for each record.
    /// </summary>
    public interface IRecordFactory
    {
        /// <summary>
        /// Converts a single line buffer into a <see cref="Record"/>, renting a
        /// char[] from the pool to hold the textual part.
        /// </summary>
        Record Create( ILineBuffer lineBuffer );
    }
}
