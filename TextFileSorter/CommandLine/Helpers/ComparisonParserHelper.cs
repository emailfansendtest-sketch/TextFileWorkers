using System.Linq;

namespace TextFileSorter.CommandLine.Helpers
{
    /// <summary>
    /// Parses textual representations of <see cref="StringComparison"/> values,
    /// accepting common separators and casing (e.g. "OrdinalIgnoreCase", "ordinal-ignore-case", "ordinal_ignore_case").
    /// </summary>
    internal static class ComparisonParserHelper
    {
        private static Dictionary<string, StringComparison> _encodingMap =
            Enum.GetValues<StringComparison>().ToDictionary( v => v.ToString().ToLowerInvariant(), v => v );

        /// <summary>
        /// Parses <paramref name="raw"/> into a <see cref="StringComparison"/> value.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is not supported.</exception>
        public static StringComparison Parse( string raw )
        {
            var s = raw.Trim()
                .Replace( "_", "" )
                .Replace( "-", "" )
                .ToLowerInvariant();

            if( _encodingMap.ContainsKey(s) )
            {
                return _encodingMap[s];
            }

            throw new ArgumentException( $"Unsupported comparison: {raw}. Supported: { string.Join( ',', _encodingMap.Keys ) } ");
        }
    }
}
