namespace Common.Memory
{
    /// <summary>
    /// Pool of char[] buffers used to store record text during chunk creation.
    /// </summary>
    public interface IMemoryBufferPool
    {
        /// <summary>Rents a char array with at least the requested length.</summary>
        char[] Lease( int textLength );

        /// <summary>Returns a previously leased buffer to the pool (subject to size limits).</summary>
        void Relinquish( char[] leased );
    }
}
