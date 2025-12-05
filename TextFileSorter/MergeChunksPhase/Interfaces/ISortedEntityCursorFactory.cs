
namespace TextFileSorter.MergeChunksPhase.Interfaces
{
    /// <summary>
    /// Factory for creating <see cref="ISortedEntityCursor"/> instances for run files.
    /// </summary>
    public interface ISortedEntityCursorFactory
    {
        /// <summary>Creates a new cursor for the specified run file.</summary>
        ISortedEntityCursor Create( string filePath );
    }
}
