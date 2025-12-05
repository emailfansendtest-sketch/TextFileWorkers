#nullable enable
using TextFileSorter.Utilities.IO.Readers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.Factories
{
    public sealed class SingleReconstructorFactory : IChunkedLineReconstructorFactory
    {
        private readonly IChunkedLineReconstructor _instance;

        public int CreateCalls { get; private set; }

        public SingleReconstructorFactory( IChunkedLineReconstructor instance ) => _instance = instance;

        public IChunkedLineReconstructor Create()
        {
            CreateCalls++;
            return _instance;
        }
    }
}
