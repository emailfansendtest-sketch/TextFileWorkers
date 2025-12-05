
namespace TextFileSorter.Utilities.IO.Readers.Interfaces
{
    /// <summary>
    /// Low-level reader that exposes file content as fixed-size char blocks.
    /// </summary>
    public interface IInputFileReader : IDisposable
    {
        /// <summary>Number of valid characters in the current buffer.</summary>
        int Length { get; }

        /// <summary>
        /// Fills the provided buffer with the next block of characters.
        /// Returns <c>false</c> at EOF.
        /// </summary>
        bool Fill( char[] buffer );
    }
}