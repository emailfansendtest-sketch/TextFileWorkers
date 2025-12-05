using Microsoft.Extensions.Options;
using System.Text;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter.CreateChunksPhase.Implementations
{
    /// <summary>
    /// Default implementation of <see cref="ISorterChunkCreationPhaseSettings"/> that derives
    /// runtime parameters from <see cref="SorterOptions"/> and <see cref="ISorterFileSystemLayout"/>.
    /// </summary>
    internal class SorterChunkCreationPhaseSettings : ISorterChunkCreationPhaseSettings
    {
        public SorterChunkCreationPhaseSettings( IOptions<SorterOptions> options, ISorterFileSystemLayout fileSystemLayout )
        {
            var optionsValue = options.Value;
            DegreeOfParallelism = optionsValue.CreateDegreeOfParallelism;

            QueueCapacity = optionsValue.CreateQueueCapacity;

            Comparer = new RecordComparer( optionsValue.Comparison );

            ProducerMemoryLimitBytes = optionsValue.MemoryLimitMb * 1024L * 1024L;

            FileBufferChars = optionsValue.FileBufferChars;

            RecordCapacity = optionsValue.RecordCapacity;

            InputPath = fileSystemLayout.InputPath;

            TempDirectory = fileSystemLayout.TempDirectory;

            Encoding = optionsValue.Encoding;

            MaxPooledTextChars = optionsValue.MaxPooledTextChars;
        }

        public int QueueCapacity { get; }

        public int DegreeOfParallelism { get; }

        public string TempDirectory { get; set; }

        public Encoding Encoding { get; }

        public IComparer<Record> Comparer { get; }

        public long ProducerMemoryLimitBytes { get; }

        public string InputPath { get; set; }

        public int MaxPooledTextChars { get; }

        public int FileBufferChars { get; }

        public int RecordCapacity { get; }
    }
}
