using System.Globalization;

namespace Common.CommandLine.Helpers
{
    /// <summary>
    /// Parses integers using invariant culture to keep behavior stable across locales.
    /// </summary>
    public static class IntParserHelper
    {
        public static int ParseInt( string raw )
            => int.Parse( raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture );
    }
}
