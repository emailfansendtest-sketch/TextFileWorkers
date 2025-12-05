#nullable enable
using Common.IO.Writers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.IO
{
    public sealed class CapturingOutputFileWriterFactory : IOutputFileWriterFactory
    {
        private readonly IOutputFileWriter _writer;

        public CapturingOutputFileWriterFactory( IOutputFileWriter writer ) => _writer = writer;

        public string? LastCreatedPath { get; private set; }

        public IOutputFileWriter Create( string path )
        {
            LastCreatedPath = path;
            return _writer;
        }
    }
}
