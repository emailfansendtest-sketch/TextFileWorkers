using TextFileSorter.CreateChunksPhase.Models;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Comparer used to sort <see cref="Record"/> instances by text, then by number.
    /// </summary>
    public sealed class RecordComparer : IComparer<Record>
    {
        private readonly StringComparison _comparison;
        public RecordComparer( StringComparison comparison ) => _comparison = comparison;

        public int Compare( Record x, Record y )
        {
            var textX = x.TextSpan;
            var textY = y.TextSpan;

            int c = textX.CompareTo( textY, _comparison );
            if(c != 0)
            {
                return c;
            }
            return x.Number.CompareTo( y.Number );
        }
    }
}
