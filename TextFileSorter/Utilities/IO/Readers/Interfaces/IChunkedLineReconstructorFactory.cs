
namespace TextFileSorter.Utilities.IO.Readers.Interfaces
{
    /// <summary>
    /// Factory's interface for creating <see cref="IChunkedLineReconstructor"/> instances.
    /// </summary>
    public interface IChunkedLineReconstructorFactory
    {
        IChunkedLineReconstructor Create();
    }
}
