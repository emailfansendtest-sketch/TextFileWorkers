
namespace TextFileSorter.Utilities.Records.Interfaces
{
    /// <summary>
    /// Extracts the numeric prefix and textual payload from a line of the form
    /// "number. text".
    /// </summary>
    public interface ILineContentExtractor
    {
        /// <summary>
        /// Parses the line span, returning the numeric value and the position/length
        /// of the textual part within the span.
        /// </summary>
        void Extract( ReadOnlySpan<char> span, out ulong number, out int textStart, out int textLength );
    }
}
