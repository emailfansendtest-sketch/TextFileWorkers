
namespace TextFileGenerator.Utilities.Generation
{
    /// <summary>
    /// Fast pseudo-random number generator (xorshift64*) used to avoid heavy RNG overhead in hot loops.
    /// </summary>
    public struct XorShift64Star
    {
        private ulong _state;

        public XorShift64Star( ulong seed ) => _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;

        public ulong NextU64()
        {
            ulong x = _state;
            x ^= x >> 12;
            x ^= x << 25;
            x ^= x >> 27;
            _state = x;
            return x * 2685821657736338717UL;
        }

        public uint NextU32() => (uint)( NextU64() >> 32 );

        public int NextInt( int exclusiveMax ) => exclusiveMax <= 1 ? 0 : (int)( NextU64() % (uint)exclusiveMax );

        public int NextIntRange( int minInclusive, int maxInclusive )
        {
            if(maxInclusive < minInclusive)
            {
                (minInclusive, maxInclusive) = (maxInclusive, minInclusive);
            }
            int span = maxInclusive - minInclusive + 1;
            return minInclusive + NextInt( span );
        }

        public ulong NextULongRange( ulong minInclusive, ulong maxInclusive )
        {
            if(maxInclusive < minInclusive)
            {
                (minInclusive, maxInclusive) = (maxInclusive, minInclusive);
            }
            ulong span = maxInclusive - minInclusive + 1UL;
            return minInclusive + ( NextU64() % span );
        }

        public bool NextDoubleLessThan( double p01 )
        {
            if(p01 <= 0) return false;
            if(p01 >= 1) return true;

            // 53-bit fraction
            ulong v = NextU64() >> 11;
            double d = v / (double)( 1UL << 53 );
            return d < p01;
        }

        public long NextLongRange( long minInclusive, long maxInclusive )
        {
            if(maxInclusive < minInclusive)
            {
                (minInclusive, maxInclusive) = (maxInclusive, minInclusive);
            }
            ulong span = (ulong)( maxInclusive - minInclusive ) + 1UL;
            return minInclusive + (long)( NextU64() % span );
        }
    }
}
