using Common.IO.Writers.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.MergeChunksPhase.Implementations;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.UnitTests.TestDoubles.IO;
using TextFileSorter.UnitTests.TestDoubles.LineBuffers;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.MergeChunksPhase
{
    public class SorterChunkMergeJobRunnerTests
    {
        [Fact]
        public void Run_MergesSingleRun_WritesAllLinesInOrder_DisposesCursor_AndReturnsOutputPath()
        {
            // Arrange
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) ),
                MaxMergeDegree = 8
            };

            var cursor = new FakeCursor( Keys(
                (3UL, "ccc"),
                (4UL, "ddd"),
                (5UL, "eee")
            ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "run1.txt" ] = cursor
            } );

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "run1.txt" },
                OutputRun = "out.txt"
            };

            // Act
            var output = sut.Run( job );

            // Assert
            Assert.Equal( "out.txt", output );
            Assert.Equal( "out.txt", writerFactory.LastCreatedPath );

            Assert.Equal( new[] { 3UL, 4UL, 5UL }, writer.Writes.Select( w => w.Number ).ToArray() );
            Assert.Equal( new[] { "ccc", "ddd", "eee" }, writer.Writes.Select( w => w.Text ).ToArray() );

            Assert.True( writer.WasDisposed );
            Assert.Equal( 1, cursor.DisposeCount );
            Assert.Equal( new[] { "run1.txt" }, cursorFactory.CreatedForPaths );
        }

        [Fact]
        public void Run_KWayMergeAcrossRuns_ProducesGloballySortedOutput_ByNumberComparer()
        {
            // Arrange
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) ),
                MaxMergeDegree = 8
            };

            var c1 = new FakeCursor( Keys( (1UL, "a"), (4UL, "d"), (7UL, "g") ) );
            var c2 = new FakeCursor( Keys( (2UL, "b"), (5UL, "e"), (8UL, "h") ) );
            var c3 = new FakeCursor( Keys( (3UL, "c"), (6UL, "f"), (9UL, "i") ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "r1" ] = c1,
                [ "r2" ] = c2,
                [ "r3" ] = c3
            } );

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "r1", "r2", "r3" },
                OutputRun = "out.txt"
            };

            // Act
            _ = sut.Run( job );

            // Assert
            Assert.Equal( Enumerable.Range( 1, 9 ).Select( i => (ulong)i ).ToArray(),
                         writer.Writes.Select( w => w.Number ).ToArray() );

            Assert.True( writer.WasDisposed );
            Assert.Equal( 1, c1.DisposeCount );
            Assert.Equal( 1, c2.DisposeCount );
            Assert.Equal( 1, c3.DisposeCount );
        }

        [Fact]
        public void Run_UsesProvidedComparer_NotImplicitNumberOrder()
        {
            // Arrange
            // Compare by Text (ordinal) then by Number.
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) =>
                {
                    int t = a.TextSpan.SequenceCompareTo( b.TextSpan );
                    return t != 0 ? t : a.Number.CompareTo( b.Number );
                } ),
                MaxMergeDegree = 8
            };

            // Note: numbers are "out of order" if you were sorting by Number.
            // With text comparer: "a..." comes before "b..." regardless of number.
            var c1 = new FakeCursor( Keys( (100UL, "b_text") ) );
            var c2 = new FakeCursor( Keys( (1UL, "a_text") ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "r1" ] = c1,
                [ "r2" ] = c2
            } );

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "r1", "r2" },
                OutputRun = "out.txt"
            };

            // Act
            _ = sut.Run( job );

            // Assert: output ordered by text ("a_text" then "b_text")
            Assert.Equal( new[] { "a_text", "b_text" }, writer.Writes.Select( w => w.Text ).ToArray() );
            Assert.Equal( new[] { 1UL, 100UL }, writer.Writes.Select( w => w.Number ).ToArray() );
        }

        [Fact]
        public void Run_WhenACursorIsEmpty_DisposesItImmediately_AndWritesNothingFromIt()
        {
            // Arrange
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) ),
                MaxMergeDegree = 8
            };

            var empty = new FakeCursor( Keys() ); // no keys
            var nonEmpty = new FakeCursor( Keys( (2UL, "b"), (3UL, "c") ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "empty" ] = empty,
                [ "nonEmpty" ] = nonEmpty
            } );

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "empty", "nonEmpty" },
                OutputRun = "out.txt"
            };

            // Act
            _ = sut.Run( job );

            // Assert
            Assert.Equal( new[] { 2UL, 3UL }, writer.Writes.Select( w => w.Number ).ToArray() );
            Assert.Equal( 1, empty.DisposeCount );
            Assert.Equal( 1, nonEmpty.DisposeCount );
        }

        [Fact]
        public void Run_WhenWriterThrows_Rethrows_AndDisposesAllCursors_AndWriter()
        {
            // Arrange
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) ),
                MaxMergeDegree = 8
            };

            var c1 = new FakeCursor( Keys( (1UL, "a"), (3UL, "c") ) );
            var c2 = new FakeCursor( Keys( (2UL, "b"), (4UL, "d") ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "r1" ] = c1,
                [ "r2" ] = c2
            } );

            var writer = new CapturingOutputFileWriter { ThrowOnWriteIndex = 1 }; // throw on 2nd write
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "r1", "r2" },
                OutputRun = "out.txt"
            };

            // Act + Assert
            Assert.Throws<InvalidOperationException>( () => sut.Run( job ) );

            Assert.True( writer.WasDisposed );
            Assert.Equal( 1, c1.DisposeCount );
            Assert.Equal( 1, c2.DisposeCount );

            // First write may have succeeded.
            Assert.InRange( writer.Writes.Count, 0, 1 );
        }

        [Fact]
        public void Run_WhenCursorMoveNextThrows_Rethrows_AndDisposesWriter_AndAllCursors()
        {
            // Arrange
            var settings = new TestMergeSettings
            {
                Comparer = Comparer<MergeKey>.Create( ( a, b ) => a.Number.CompareTo( b.Number ) ),
                MaxMergeDegree = 8
            };

            var throwing = new FakeCursor( Keys( (1UL, "a") ) ) { ThrowOnMoveNextCall = 2 }; // throws on 2nd MoveNext
            var normal = new FakeCursor( Keys( (2UL, "b") ) );

            var cursorFactory = new MappingCursorFactory( new Dictionary<string, ISortedEntityCursor>
            {
                [ "throw" ] = throwing,
                [ "ok" ] = normal
            } );

            var writer = new CapturingOutputFileWriter();
            var writerFactory = new CapturingOutputFileWriterFactory( writer );

            var sut = new SorterChunkMergeJobRunner(
                settings,
                cursorFactory,
                writerFactory,
                NullLoggerFactory.Instance );

            var job = new MergeJob
            {
                InputRuns = new List<string> { "throw", "ok" },
                OutputRun = "out.txt"
            };

            // Act + Assert
            Assert.Throws<InvalidOperationException>( () => sut.Run( job ) );

            Assert.True( writer.WasDisposed );
            Assert.Equal( 1, throwing.DisposeCount );
            Assert.Equal( 1, normal.DisposeCount );
        }

        // ---------------- Helpers / fakes ----------------

        private static List<MergeKey> Keys( params (ulong number, string text)[] items )
            => items.Select( i => MakeKey( i.number, i.text ) ).ToList();

        private static MergeKey MakeKey( ulong number, string text )
        {
            var line = new TestLineBuffer( text );
            return new MergeKey( line, textStart: 0, textLength: text.Length, number: number );
        }

        private sealed class TestMergeSettings : ISorterChunkMergePhaseSettings
        {
            // IRuntimeSettings
            public int QueueCapacity { get; set; } = 128;
            public int DegreeOfParallelism { get; set; } = 1;
            public string TempDirectory { get; set; } = "";
            public int FileBufferChars { get; set; } = 8 * 1024;
            public Encoding Encoding { get; set; } = Encoding.UTF8;

            // ISorterChunkMergePhaseSettings
            public IComparer<MergeKey> Comparer { get; set; } = Comparer<MergeKey>.Default;
            public int MaxMergeDegree { get; set; } = 8;
        }

        private sealed class MappingCursorFactory : ISortedEntityCursorFactory
        {
            private readonly Dictionary<string, ISortedEntityCursor> _map;
            public List<string> CreatedForPaths { get; } = new();

            public MappingCursorFactory( Dictionary<string, ISortedEntityCursor> map ) => _map = map;

            public ISortedEntityCursor Create( string filePath )
            {
                CreatedForPaths.Add( filePath );
                return _map[ filePath ];
            }
        }

        private sealed class FakeCursor : ISortedEntityCursor
        {
            private readonly List<MergeKey> _keys;
            private int _pos = -1;

            public int DisposeCount { get; private set; }
            public int MoveNextCallCount { get; private set; }
            public int? ThrowOnMoveNextCall { get; set; }

            public FakeCursor( List<MergeKey> keys ) => _keys = keys;

            public MergeKey CurrentKey { get; private set; }

            public bool MoveNext()
            {
                MoveNextCallCount++;
                if(ThrowOnMoveNextCall.HasValue && MoveNextCallCount == ThrowOnMoveNextCall.Value)
                    throw new InvalidOperationException( "MoveNext boom" );

                _pos++;
                if(_pos >= _keys.Count)
                    return false;

                CurrentKey = _keys[ _pos ];
                return true;
            }

            public void Dispose() => DisposeCount++;
        }
    }
}
