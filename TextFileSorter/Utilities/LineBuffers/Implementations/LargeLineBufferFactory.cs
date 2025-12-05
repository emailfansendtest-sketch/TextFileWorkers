using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Factory for creating <see cref="LargeLineBuffer"/> instances.
    /// </summary>
    internal class LargeLineBufferFactory : ILargeLineBufferFactory
    {
        public ILargeLineBuffer Create( int capacityChars, ILargeLineBufferPool owner )
            => new LargeLineBuffer( owner, capacityChars );
    }
}
