using System.Globalization;

namespace TextFileGenerator.CommandLine.Helpers
{
    /// <summary>
    /// Parses human-friendly sizes (e.g. "10MB", "1.5GiB") into bytes.
    /// </summary>
    internal static class SizeParserHelper
    {
        // Supports: 123, 10KB, 10MB, 10GB, 10TB (decimal 1000)
        //           10KiB, 10MiB, 10GiB, 10TiB (binary 1024)
        public static long ParseToBytes( string s )
        {
            s = s.Trim();
            if(s.Length == 0) throw new FormatException( "Empty size." );

            int i = 0;
            while(i < s.Length &&
                ( char.IsDigit( s[ i ] ) || s[ i ] == '.' || s[ i ] == '_' ))
            {
                i++;
            }

            var num = s[ ..i ].Replace( "_", "" );
            var unit = s[ i.. ].Trim().ToUpperInvariant();

            if(!double.TryParse( num, NumberStyles.Float, CultureInfo.InvariantCulture, out double v ))
                throw new FormatException( $"Invalid number: {num}" );

            double m = unit switch
            {
                "" or "B" => 1,
                "KB" => 1_000d,
                "MB" => 1_000_000d,
                "GB" => 1_000_000_000d,
                "TB" => 1_000_000_000_000d,
                "KIB" => 1024d,
                "MIB" => 1024d * 1024d,
                "GIB" => 1024d * 1024d * 1024d,
                "TIB" => 1024d * 1024d * 1024d * 1024d,
                _ => throw new FormatException( $"Unknown unit: {unit}" )
            };

            double bytes = v * m;
            if(bytes > long.MaxValue)
            {
                throw new OverflowException( "Size too large." );
            }
            return (long)bytes;
        }
    }
}
