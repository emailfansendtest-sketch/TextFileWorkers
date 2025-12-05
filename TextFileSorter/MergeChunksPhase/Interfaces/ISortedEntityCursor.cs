using TextFileSorter.MergeChunksPhase.Models;

namespace TextFileSorter.MergeChunksPhase.Interfaces
{
    /// <summary>
    /// Cursor over a single sorted run file, exposing the current key and advancing
    /// in sorted order.
    /// </summary>
    public interface ISortedEntityCursor : IDisposable
    {
        /// <summary>The current key at the cursor's position.</summary>
        MergeKey CurrentKey { get; }

        /// <summary>
        /// Advances the cursor to the next key, returning <c>false</c> when the end is reached.
        /// </summary>
        bool MoveNext();
    }
}
