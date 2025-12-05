using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// Factory for creating <see cref="IChunkedLineReconstructor"/> instances.
    /// </summary>
    internal class ChunkedLineReconstructorFactory : IChunkedLineReconstructorFactory
    {
        private readonly ILargeLineBufferPool _pool;

        public ChunkedLineReconstructorFactory( ILargeLineBufferPool pool )
        {
            _pool = pool;
        }

        public IChunkedLineReconstructor Create()
            => new ChunkedLineReconstructor( _pool );
    }
}
