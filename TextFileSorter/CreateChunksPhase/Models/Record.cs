using Common.IO.Writers.Interfaces;

namespace TextFileSorter.CreateChunksPhase.Models
{
    /// <summary>
    /// In-memory representation of a single input line, split into numeric and textual parts.
    /// The textual part is stored in a pooled char buffer.
    /// </summary>
    public struct Record
    {
        /// <summary>Pooled char buffer containing the textual part of the line.</summary>
        public char[] TextBuffer;

        /// <summary>Number of valid characters in <see cref="TextBuffer"/>.</summary>
        public int TextLength;

        /// <summary>Numeric key parsed from the start of the line.</summary>
        public ulong Number { get; set; }

        /// <summary>
        /// Returns a span over the textual part of the record.
        /// </summary>
        public ReadOnlySpan<char> TextSpan => TextBuffer.AsSpan( 0, TextLength );

        /// <summary>
        /// Rough estimate of the memory footprint of this record (used by the producer
        /// to decide when to flush a batch).
        /// </summary>
        public long EstimatedBytes => (long)TextBuffer.Length * sizeof( char ) + 32;
    }
}
