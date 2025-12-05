
namespace TextFileGenerator.MergePartsPhase
{
    /// <summary>
    /// Read-only settings used by the merge phase.
    /// </summary>
    public interface IPartMergeSettings
    {
        int FileBufferChars { get; }
    }
}
