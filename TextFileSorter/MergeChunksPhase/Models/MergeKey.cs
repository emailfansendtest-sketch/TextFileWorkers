using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.MergeChunksPhase.Models
{
    /// <summary>
    /// Lightweight key used during merging: holds a reference to a line buffer and
    /// the slice that represents the text, plus the numeric key.
    /// </summary>
    public struct MergeKey
    {
        /// <summary>Underlying line buffer that owns the characters.</summary>
        public readonly ILineBuffer Line;

        /// <summary>Start index of the textual part within <see cref="Line"/>.</summary>
        public readonly int TextStart;

        /// <summary>Length of the textual part in characters.</summary>
        public readonly int TextLength;

        /// <summary>Numeric key from the line prefix.</summary>
        public ulong Number { get; }

        public MergeKey( ILineBuffer line, int textStart, int textLength, ulong number )
        {
            Line = line;
            TextStart = textStart;
            TextLength = textLength;
            Number = number;
        }

        /// <summary>Read-only view over the textual part of the line.</summary>
        public ReadOnlySpan<char> TextSpan
        {
            get
            {
                var buffer = Line.Buffer;
                return buffer.AsSpan( TextStart, TextLength );
            }
        }
    }
}