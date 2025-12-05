#nullable enable
using Common.Memory;

namespace TextFileSorter.UnitTests.TestDoubles.Memory
{
    public sealed class CapturingMemoryBufferPool : IMemoryBufferPool
    {
        public List<char[]> Relinquished { get; } = new();

        public char[] Lease( int textLength ) => throw new NotSupportedException( "Not used by these tests." );
        public void Relinquish( char[] leased ) => Relinquished.Add( leased );
    }
}
