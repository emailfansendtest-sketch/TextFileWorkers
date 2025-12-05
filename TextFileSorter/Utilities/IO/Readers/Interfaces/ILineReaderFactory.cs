
namespace TextFileSorter.Utilities.IO.Readers.Interfaces
{
    /// <summary>
    /// Factory for creating line readers for specific files.
    /// </summary>
    public interface ILineReaderFactory
    {
        /// <summary>Creates a new line reader for the specified file path.</summary>
        ILineReader Create( string filePath );
    }
}
