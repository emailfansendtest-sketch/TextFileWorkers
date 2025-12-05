using Common.IO.Writers.Interfaces;
using Common.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.CreateChunksPhase.Implementations;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.UnitTests.TestDoubles.IO;
using TextFileSorter.UnitTests.TestDoubles.Memory;
using Record = TextFileSorter.CreateChunksPhase.Models.Record;

namespace TextFileSorter.UnitTests.CreateChunksPhase
{
    public class SorterCreateChunkFileJobRunnerTests
    {
        [Fact]
        public void Run_SortsRecords_WritesInSortedOrder_DisposesWriter_RelinquishesEligibleBuffers_AndReturnsRunPath()
        {
            // Arrange
            var settings = new TestSettings
            {
                TempDirectory = "temp",
                MaxPooledTextChars = 1024,
                Comparer = Comparer<Record>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) )
            };

            var pool = new CapturingMemoryBufferPool();

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterCreateChunkFileJobRunner(
                settings,
                pool,
                writerFactory,
                NullLoggerFactory.Instance );

            var r2 = MakeRecord( 2, "bbb", bufferExtraChars: 0 );
            var r1 = MakeRecord( 1, "aaa", bufferExtraChars: 0 );

            var job = new ChunkJob { Records = new List<Record> { r2, r1 } };

            // Act
            var path = sut.Run( job );

            // Assert: writer factory used with returned path
            Assert.Equal( path, writerFactory.LastCreatedPath );
            AssertRunPathLooksValid( settings.TempDirectory, path );

            // Assert: writes are in sorted order (by Number)
            Assert.Equal( new[] { 1UL, 2UL }, writer.Writes.Select( w => w.Number ).ToArray() );
            Assert.Equal( new[] { "aaa", "bbb" }, writer.Writes.Select( w => w.Text ).ToArray() );

            // Assert: writer disposed
            Assert.True( writer.WasDisposed );

            // Assert: eligible buffers relinquished
            Assert.Equal( 2, pool.Relinquished.Count );
            Assert.Contains( r1.TextBuffer, pool.Relinquished );
            Assert.Contains( r2.TextBuffer, pool.Relinquished );

            // Assert: list is also sorted in-place
            Assert.Equal( new[] { 1UL, 2UL }, job.Records.Select( r => r.Number ).ToArray() );
        }

        [Fact]
        public void Run_DoesNotRelinquishBuffersOverMaxPooledTextChars()
        {
            // Arrange
            var settings = new TestSettings
            {
                TempDirectory = "temp",
                MaxPooledTextChars = 8, // small max
                Comparer = Comparer<Record>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) )
            };

            var pool = new CapturingMemoryBufferPool();
            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterCreateChunkFileJobRunner(
                settings,
                pool,
                writerFactory,
                NullLoggerFactory.Instance );

            var small = MakeRecord( 1, "abc", bufferExtraChars: 0 );   // buffer len = 3
            var large = MakeRecord( 2, "xyz", bufferExtraChars: 100 ); // buffer len = 3 + 100 = 103

            var job = new ChunkJob { Records = new List<Record> { large, small } };

            // Act
            _ = sut.Run( job );

            // Assert
            Assert.Contains( small.TextBuffer, pool.Relinquished );
            Assert.DoesNotContain( large.TextBuffer, pool.Relinquished );
            Assert.True( writer.WasDisposed );
        }

        [Fact]
        public void Run_WhenWriteLineThrows_StillRelinquishesEligibleBuffers_DisposesWriter_AndRethrows()
        {
            // Arrange
            var settings = new TestSettings
            {
                TempDirectory = "temp",
                MaxPooledTextChars = 1024,
                Comparer = Comparer<Record>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) )
            };

            var pool = new CapturingMemoryBufferPool();

            var writer = new CapturingOutputFileWriter { ThrowOnWriteIndex = 1 }; // throw on 2nd write
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterCreateChunkFileJobRunner(
                settings,
                pool,
                writerFactory,
                NullLoggerFactory.Instance );

            var r1 = MakeRecord( 1, "aaa" );
            var r2 = MakeRecord( 2, "bbb" );

            var job = new ChunkJob { Records = new List<Record> { r2, r1 } };

            // Act + Assert
            Assert.Throws<InvalidOperationException>( () => sut.Run( job ) );

            // Writer disposed even on exception
            Assert.True( writer.WasDisposed );

            // Buffers always released in finally
            Assert.Contains( r1.TextBuffer, pool.Relinquished );
            Assert.Contains( r2.TextBuffer, pool.Relinquished );
        }

        [Fact]
        public void Run_WhenWriterFactoryThrows_StillRelinquishesEligibleBuffers_AndRethrows()
        {
            // Arrange
            var settings = new TestSettings
            {
                TempDirectory = "temp",
                MaxPooledTextChars = 1024,
                Comparer = Comparer<Record>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) )
            };

            var pool = new CapturingMemoryBufferPool();

            var writerFactory = new ThrowingOutputWriterFactory( new IOException( "factory boom" ) );

            var sut = new SorterCreateChunkFileJobRunner(
                settings,
                pool,
                writerFactory,
                NullLoggerFactory.Instance );

            var r1 = MakeRecord( 1, "aaa" );
            var r2 = MakeRecord( 2, "bbb" );

            var job = new ChunkJob { Records = new List<Record> { r2, r1 } };

            // Act + Assert
            Assert.Throws<IOException>( () => sut.Run( job ) );

            // Factory captured the intended output path (even though it threw)
            Assert.NotNull( writerFactory.LastAttemptedPath );
            AssertRunPathLooksValid( settings.TempDirectory, writerFactory.LastAttemptedPath! );

            // Buffers always released in finally
            Assert.Contains( r1.TextBuffer, pool.Relinquished );
            Assert.Contains( r2.TextBuffer, pool.Relinquished );
        }

        [Fact]
        public void Run_WhenComparerThrows_DoesNotCreateWriter_ButStillRelinquishesEligibleBuffers_AndRethrows()
        {
            // Arrange
            var settings = new TestSettings
            {
                TempDirectory = "temp",
                MaxPooledTextChars = 1024,
                Comparer = new ThrowingComparer()
            };

            var pool = new CapturingMemoryBufferPool();

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterCreateChunkFileJobRunner(
                settings,
                pool,
                writerFactory,
                NullLoggerFactory.Instance );

            var r1 = MakeRecord( 1, "aaa" );
            var r2 = MakeRecord( 2, "bbb" );

            var job = new ChunkJob { Records = new List<Record> { r2, r1 } };

            // Act + Assert
            Assert.Throws<InvalidOperationException>( () => sut.Run( job ) );

            // Since sort threw, writer should never be created/used
            Assert.Null( writerFactory.LastCreatedPath );
            Assert.False( writer.WasDisposed );
            Assert.Empty( writer.Writes );

            // Buffers still released in finally
            Assert.Contains( r1.TextBuffer, pool.Relinquished );
            Assert.Contains( r2.TextBuffer, pool.Relinquished );
        }

        // ----------------- helpers -----------------

        private static Record MakeRecord( ulong number, string text, int bufferExtraChars = 0 )
        {
            var buf = new char[ text.Length + bufferExtraChars ];
            text.AsSpan().CopyTo( buf.AsSpan( 0, text.Length ) );

            return new Record
            {
                Number = number,
                TextBuffer = buf,
                TextLength = text.Length
            };
        }

        private static void AssertRunPathLooksValid( string expectedTempDir, string actualPath )
        {
            static string NormDir( string s ) => s.TrimEnd( Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar );

            Assert.Equal( NormDir( expectedTempDir ), NormDir( Path.GetDirectoryName( actualPath ) ?? "" ) );

            var file = Path.GetFileName( actualPath );
            Assert.StartsWith( "run_", file, StringComparison.Ordinal );
            Assert.EndsWith( ".txt", file, StringComparison.Ordinal );

            var middle = file.Substring( "run_".Length, file.Length - "run_".Length - ".txt".Length );
            Assert.Equal( 32, middle.Length );
            Assert.All( middle, c => Assert.True( Uri.IsHexDigit( c ), $"Non-hex char '{c}' in guid section." ) );
        }

        private sealed class TestSettings : ISorterChunkCreationPhaseSettings
        {
            public int QueueCapacity { get; set; } = 128;
            public int DegreeOfParallelism { get; set; } = 1;
            public string TempDirectory { get; set; } = "";
            public int FileBufferChars { get; set; } = 8 * 1024;
            public Encoding Encoding { get; set; } = Encoding.UTF8;

            public IComparer<Record> Comparer { get; set; } = Comparer<Record>.Default;
            public long ProducerMemoryLimitBytes { get; set; } = 0; // not used here
            public int RecordCapacity { get; set; } = 0;            // not used here
            public string InputPath { get; set; } = "";             // not used here
            public int MaxPooledTextChars { get; set; } = 1024;
        }

        private sealed class ThrowingOutputWriterFactory : IOutputFileWriterFactory
        {
            private readonly Exception _ex;

            public ThrowingOutputWriterFactory( Exception ex ) => _ex = ex;

            public string? LastAttemptedPath { get; private set; }

            public IOutputFileWriter Create( string path )
            {
                LastAttemptedPath = path;
                throw _ex;
            }
        }

        private sealed class ThrowingComparer : IComparer<Record>
        {
            public int Compare( Record x, Record y ) => throw new InvalidOperationException( "compare boom" );
        }
    }
}
