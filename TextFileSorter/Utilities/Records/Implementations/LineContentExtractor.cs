using System.Globalization;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.Utilities.Records.Implementations
{
    /// <summary>
    /// Default implementation of <see cref="ILineContentExtractor"/> that assumes
    /// the "number. text" format and uses invariant culture for numeric parsing.
    /// </summary>
    internal class LineContentExtractor : ILineContentExtractor
    {
        public void Extract( ReadOnlySpan<char> lineSpan, out ulong number, out int textStart, out int textLength )
        {
            int dot = lineSpan.IndexOf( '.' );
            if( dot <= 0 )
            {
                throw new FormatException( "Invalid line: missing '.'." );
            }

            if( !ulong.TryParse( lineSpan.Slice( 0, dot ), NumberStyles.None, CultureInfo.InvariantCulture, out number ) )
            {
                throw new FormatException( "Invalid line: number parse failed." );
            }

            int start = dot + 1;
            if( start < lineSpan.Length && lineSpan[ start ] == ' ' )
            {
                start++;
            }

            if( start > lineSpan.Length )
            {
                throw new FormatException( "Invalid line: missing text." );
            }

            textStart = start;
            textLength = lineSpan.Length - start;
        }
    }
}