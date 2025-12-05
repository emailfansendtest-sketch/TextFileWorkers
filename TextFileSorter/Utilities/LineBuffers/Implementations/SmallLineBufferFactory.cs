using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.LineBuffers.Implementations
{
    /// <summary>
    /// Factory for creating <see cref="SmallLineBuffer"/> instances.
    /// </summary>
    internal class SmallLineBufferFactory : ISmallLineBufferFactory
    {
        public ILineBuffer Create( int capacityChars, ISmallLineBufferPool owner )
            => new SmallLineBuffer( owner, capacityChars );
    }
}