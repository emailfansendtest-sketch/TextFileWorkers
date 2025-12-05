using Microsoft.Extensions.Options;
using System.Text;

using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Default settings for the merge phase derived from <see cref="SorterOptions"/>.
    /// </summary>
    public class SorterChunkMergePhaseSettings : ISorterChunkMergePhaseSettings
    {
        public SorterChunkMergePhaseSettings( IOptions<SorterOptions> options, ISorterFileSystemLayout fileSystemLayout )
        {
            var optionsValue = options.Value;
            DegreeOfParallelism = optionsValue.MergeDegreeOfParallelism;

            QueueCapacity = optionsValue.MergeQueueCapacity;

            TempDirectory = fileSystemLayout.TempDirectory;

            Encoding = optionsValue.Encoding;

            MaxMergeDegree = optionsValue.MaxMergeDegree;

            FileBufferChars = optionsValue.FileBufferChars;

            Comparer = new SorterMergeKeyComparer( optionsValue.Comparison );
        }

        public int QueueCapacity { get; }

        public int DegreeOfParallelism { get; }

        public string TempDirectory { get; set; }

        public Encoding Encoding { get; }

        public IComparer<MergeKey> Comparer { get; }

        public int MaxMergeDegree { get; }

        public int FileBufferChars { get; }
    }
}