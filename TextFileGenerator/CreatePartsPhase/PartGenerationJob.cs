using Common.ParallelJobs.Interfaces;

namespace TextFileGenerator.CreatePartsPhase
{
    /// <summary>
    /// Describes a single part-generation job (output file path and byte budget).
    /// </summary>
    public sealed class PartGenerationJob : IJob
    {
        public required int PartIndex { get; init; }
        public required string OutputPath { get; init; }
        public required long TargetBytes { get; init; }
        public required ulong Seed { get; init; }
    }
}
