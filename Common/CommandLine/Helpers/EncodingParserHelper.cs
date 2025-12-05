using System.Text;

namespace Common.CommandLine.Helpers
{
    /// <summary>
    /// Maps user-friendly encoding names (e.g. "utf8", "utf-16le") to configured <see cref="Encoding"/> instances.
    /// </summary>
    public static class EncodingParserHelper
    {
        private static Dictionary<string, Encoding> _encodingMap = new Dictionary<string, Encoding>()
        {
            { "utf8", new UTF8Encoding( encoderShouldEmitUTF8Identifier: false ) },
            { "utf-8", new UTF8Encoding( encoderShouldEmitUTF8Identifier: false ) },
            { "utf16le", new UnicodeEncoding( bigEndian: false, byteOrderMark: false ) },
            { "utf-16le", new UnicodeEncoding( bigEndian: false, byteOrderMark: false ) },
            { "unicode", new UnicodeEncoding( bigEndian: false, byteOrderMark: false ) },
        };

        public static Encoding Parse( string raw )
        {
            var encodingName = raw.Trim().ToLowerInvariant();
            
            if( _encodingMap.ContainsKey( encodingName ) )
            {
                return _encodingMap[ encodingName ];
            }

            throw new ArgumentException( $"Unsupported encoding: {raw}. Supported input options: { string.Join( ',', _encodingMap.Keys ) }" );
        }
    }
}
