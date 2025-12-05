namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>
    /// Line buffer intended for large lines that may require growth and chunk appends.
    /// </summary>
    public interface ILargeLineBuffer : ILineBuffer
    {
        /// <summary>
        /// Current buffer capacity in characters.
        /// </summary>
        int Capacity { get; }

        /// <summary>
        /// Ensures the internal buffer can hold at least <paramref name="requiredChars"/>.
        /// </summary>
        void EnsureCapacity( int requiredChars );

        /// <summary>
        /// Appends the provided span to the current line contents.
        /// </summary>
        void Append( ReadOnlySpan<char> span );
    }
}