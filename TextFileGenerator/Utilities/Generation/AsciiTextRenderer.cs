
namespace TextFileGenerator.Utilities.Generation
{
    /// <summary>
    /// Renders deterministic pseudo-random ASCII lowercase text into a destination buffer.
    /// </summary>
    internal static class AsciiTextRenderer
    {
        private const string Alphabet = "abcdefghijklmnopqrstuvwxyz";

        public static void Fill( ref uint state, Span<char> dest )
        {
            for(int i = 0; i < dest.Length; i++)
            {
                // xorshift32
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;

                dest[ i ] = Alphabet[ (int)( state % (uint)Alphabet.Length ) ];
            }
        }
    }
}
