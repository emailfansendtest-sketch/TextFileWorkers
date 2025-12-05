using System.Runtime.CompilerServices;
using TextFileSorter.MergeChunksPhase.Models;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Comparer for merge keys used by the priority queue during k-way merge.
    /// </summary>
    internal sealed class SorterMergeKeyComparer : IComparer<MergeKey>
    {
        private readonly StringComparison _comparison;
        public SorterMergeKeyComparer( StringComparison comparison ) => _comparison = comparison;

        public int Compare( MergeKey a, MergeKey b )
        {
            var aText = a.TextSpan;
            var bText = b.TextSpan;

            int c = aText.CompareTo( bText, _comparison );
            if(c != 0) return c;

            c = a.Number.CompareTo( b.Number );
            if(c != 0) return c;

            // Tie-breaker to preserve strict ordering for PriorityQueue
            return RuntimeHelpers.GetHashCode( a.Line ).CompareTo( RuntimeHelpers.GetHashCode( b.Line ) );
        }
    }
}
