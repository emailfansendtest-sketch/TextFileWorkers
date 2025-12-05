
namespace TextFileGenerator.Utilities.Generation
{
    public readonly struct TextToken
    {
        public TextToken( uint seed, int length )
        {
            Seed = seed;
            Length = length;
        }

        public uint Seed { get; }
        public int Length { get; }
    }
}
