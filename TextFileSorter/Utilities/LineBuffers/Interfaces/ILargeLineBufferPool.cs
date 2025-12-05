
namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>Pool for <see cref="ILargeLineBuffer"/> instances.</summary>
    public interface ILargeLineBufferPool
    {
        /// <summary>
        /// Leases a large line buffer with at least the specified capacity.
        /// </summary>
        ILargeLineBuffer Lease( int minCapacityChars );

        /// <summary>
        /// Returns a large line buffer to the pool (subject to retention policy).
        /// </summary>
        void Relinquish( ILargeLineBuffer buf );
    }
}