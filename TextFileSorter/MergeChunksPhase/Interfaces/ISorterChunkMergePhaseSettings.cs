using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.Utilities.Setup;

namespace TextFileSorter.MergeChunksPhase.Interfaces
{
    /// <summary>
    /// Settings used by the merge phase, including merge fan-in and comparer.
    /// </summary>
    public interface ISorterChunkMergePhaseSettings : IRuntimeSettings
    {
        /// <summary>Comparer used to order <see cref="MergeKey"/> instances.</summary>
        IComparer<MergeKey> Comparer { get; }

        /// <summary>Maximum number of input runs merged in a single pass.</summary>
        int MaxMergeDegree { get; }
    }
}
