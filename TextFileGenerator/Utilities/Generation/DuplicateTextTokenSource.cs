using Microsoft.Extensions.Options;
using TextFileGenerator.Options;

namespace TextFileGenerator.Utilities.Generation
{
    /// <summary>
    /// Produces line-generation parameters with controllable duplicate-string rate and optional very-long-line mode.
    /// </summary>
    internal sealed class DuplicateTextTokenSource : ITextTokenSource
    {
        private readonly GeneratorOptions _options;
        private readonly TextToken[] _pool;

        public DuplicateTextTokenSource( IOptions<GeneratorOptions> options )
        {
            _options = options.Value;

            _pool = new TextToken[ Math.Max( 0, _options.DuplicatePoolSize ) ];
            var rng = new XorShift64Star( _options.Seed ^ 0xA5A5A5A5A5A5A5A5UL );

            for(int i = 0; i < _pool.Length; i++)
            {
                _pool[ i ] = new TextToken(
                    seed: rng.NextU32(),
                    length: rng.NextIntRange( _options.MinTextLen, _options.MaxTextLen ) );
            }
        }

        public void NextLineGenerationParameters( ref XorShift64Star rng,
            out ulong number,
            out int textLenChars,
            out uint textSeed )
        {
            number = rng.NextULongRange( _options.MinNumber, _options.MaxNumber );

            // Decide line length mode
            if(_options.EnableVeryLongLines && rng.NextDoubleLessThan( _options.VeryLongLineRate ))
            {
                // Convert requested BYTES to chars conservatively.
                // ASCII a-z are generated, so 1 char ~= 1 byte in UTF-8.
                long bytes = rng.NextLongRange( _options.VeryLongMinBytes, _options.VeryLongMaxBytes );
                if(bytes > int.MaxValue)
                {
                    bytes = int.MaxValue;
                }
                textLenChars = (int)bytes;
                textSeed = rng.NextU32();
            }
            else
            {
                var token = Next( ref rng );
                textLenChars = token.Length;
                textSeed = token.Seed;
            }
        }

        private TextToken Next( ref XorShift64Star rng )
        {
            if(_pool.Length != 0 && rng.NextDoubleLessThan( _options.DuplicateRate ))
                return _pool[ rng.NextInt( _pool.Length ) ];

            return new TextToken( rng.NextU32(), rng.NextIntRange( _options.MinTextLen, _options.MaxTextLen ) );
        }
    }
}
