namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>
    /// Represents a pooled buffer containing a single line of text.
    /// The buffer can be reset and returned to its pool via <see cref="Relinquish"/>.
    /// </summary>
    public interface ILineBuffer
    {
        /// <summary>
        /// Returns a span view of the valid line contents.
        /// </summary>
        ReadOnlySpan<char> AsSpan();

        /// <summary>
        /// Resets the logical length and any other state so the buffer can be reused.
        /// </summary>
        void Reset();

        /// <summary>
        /// Underlying character array.
        /// </summary>
        char[] Buffer { get; }

        /// <summary>
        /// Logical length (valid characters) in <see cref="Buffer"/>.
        /// </summary>
        int Length { get; set; }

        /// <summary>
        /// Places this buffer back to its owning pool/depot.
        /// </summary>
        void Relinquish();
    }
}