
namespace TextFileSorter.Utilities.LineBuffers.Interfaces
{
    /// <summary>Pool for small line buffers used for the anticipated majority of lines.</summary>
    public interface ISmallLineBufferPool
    {
        /// <summary>
        /// Leases a small line buffer instance.
        /// </summary>
        ILineBuffer Lease();

        /// <summary>
        /// Places a small line buffer instance back to the pool.
        /// </summary>
        void Relinquish( ILineBuffer buf );
    }
}