using TextFileSorter.MergeChunksPhase.Implementations;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.UnitTests.TestDoubles.LineBuffers;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.UnitTests.MergeChunksPhase
{
    public class SortedEntityCursorTests
    {
        [Fact]
        public void MoveNext_WhenFirstLineExists_SetsCurrentKey_AndCallsExtractorWithLineSpan()
        {
            // Arrange
            var line = TestLineBuffer.FromString( "42. hello" );

            var reader = new QueueLineReader( line );
            var extractor = new CapturingExtractor( number: 42, textStart: 4, textLength: 5 ); // "hello"

            using var sut = new SortedEntityCursor( reader, extractor );

            // Act
            var ok = sut.MoveNext();

            // Assert
            Assert.True( ok );

            Assert.Equal( "42. hello", extractor.LastSpanAsString );
            Assert.Equal( 1, extractor.CallCount );

            MergeKey key = sut.CurrentKey;
            Assert.Equal( (ulong)42, key.Number );
            Assert.Same( line, key.Line );
            Assert.Equal( 4, key.TextStart );
            Assert.Equal( 5, key.TextLength );
            Assert.Equal( "hello", key.TextSpan.ToString() );

            Assert.Equal( 0, line.RelinquishCount ); // not relinquished until next MoveNext/Dispose
        }

        [Fact]
        public void MoveNext_WhenCalledAgain_RelinquishesPreviousLine_AndAdvances()
        {
            // Arrange
            var line1 = TestLineBuffer.FromString( "1. aaa" );
            var line2 = TestLineBuffer.FromString( "2. bbb" );

            var reader = new QueueLineReader( line1, line2 );

            // extractor values don't matter much for this test
            var extractor = new CapturingExtractor( number: 0, textStart: 0, textLength: 0 );

            using var sut = new SortedEntityCursor( reader, extractor );

            // Act
            Assert.True( sut.MoveNext() ); // consumes line1
            Assert.True( sut.MoveNext() ); // should relinquish line1, then consume line2

            // Assert
            Assert.Equal( 1, line1.RelinquishCount );
            Assert.Equal( 0, line2.RelinquishCount );
            Assert.Same( line2, sut.CurrentKey.Line );
        }

        [Fact]
        public void MoveNext_WhenReaderReachesEnd_RelinquishesCurrentLine_AndReturnsFalse()
        {
            // Arrange
            var line1 = TestLineBuffer.FromString( "1. last" );

            var reader = new QueueLineReader( line1 ); // only one line
            var extractor = new CapturingExtractor( number: 1, textStart: 3, textLength: 4 );

            using var sut = new SortedEntityCursor( reader, extractor );

            Assert.True( sut.MoveNext() );
            Assert.Equal( 0, line1.RelinquishCount );

            // Act
            var ok = sut.MoveNext(); // should relinquish current line, then observe EOF

            // Assert
            Assert.False( ok );
            Assert.Equal( 1, line1.RelinquishCount );
            Assert.Equal( 1, extractor.CallCount ); // extractor called only for the first successful read
        }

        [Fact]
        public void MoveNext_WhenNoLines_ReturnsFalse_DoesNotCallExtractor_AndDoesNotRelinquishAnything()
        {
            // Arrange
            var reader = new QueueLineReader(); // empty
            var extractor = new CapturingExtractor( number: 999, textStart: 0, textLength: 0 );

            using var sut = new SortedEntityCursor( reader, extractor );

            // Act
            var ok = sut.MoveNext();

            // Assert
            Assert.False( ok );
            Assert.Equal( 0, extractor.CallCount );
        }

        [Fact]
        public void Dispose_WithCurrentLine_RelinquishesIt_AndDisposesReader()
        {
            // Arrange
            var line = TestLineBuffer.FromString( "7. zzz" );
            var reader = new QueueLineReader( line );
            var extractor = new CapturingExtractor( number: 7, textStart: 3, textLength: 3 );

            var sut = new SortedEntityCursor( reader, extractor );

            Assert.True( sut.MoveNext() );
            Assert.Equal( 0, line.RelinquishCount );
            Assert.False( reader.WasDisposed );

            // Act
            sut.Dispose();

            // Assert
            Assert.Equal( 1, line.RelinquishCount );
            Assert.True( reader.WasDisposed );
        }

        [Fact]
        public void Dispose_WithoutCurrentLine_OnlyDisposesReader()
        {
            // Arrange
            var reader = new QueueLineReader(); // no lines
            var extractor = new CapturingExtractor( number: 0, textStart: 0, textLength: 0 );

            var sut = new SortedEntityCursor( reader, extractor );

            // Act
            sut.Dispose();

            // Assert
            Assert.True( reader.WasDisposed );
        }

        [Fact]
        public void MoveNext_WhenNextReadFails_StillRelinquishesPreviousLine()
        {
            // Arrange
            var line1 = TestLineBuffer.FromString( "1. keep" );

            // Reader returns one line, then EOF (false).
            var reader = new QueueLineReader( line1 );
            var extractor = new CapturingExtractor( number: 1, textStart: 3, textLength: 4 );

            using var sut = new SortedEntityCursor( reader, extractor );

            Assert.True( sut.MoveNext() );
            Assert.Equal( 0, line1.RelinquishCount );

            // Act: second MoveNext -> should relinquish current line BEFORE trying to read the next,
            // then it will hit EOF.
            var ok = sut.MoveNext();

            // Assert
            Assert.False( ok );
            Assert.Equal( 1, line1.RelinquishCount );
            Assert.Equal( 1, extractor.CallCount ); // extractor only called for the successful first read
        }

        // -------------------- test doubles --------------------

        private sealed class QueueLineReader : ILineReader
        {
            private readonly Queue<ILineBuffer> _lines;

            public bool WasDisposed { get; private set; }

            public QueueLineReader( params ILineBuffer[] lines )
                => _lines = new Queue<ILineBuffer>( lines );

            public bool TryReadLine( out ILineBuffer? line )
            {
                if(_lines.Count == 0)
                {
                    line = null;
                    return false;
                }

                line = _lines.Dequeue();
                return true;
            }

            public void Dispose() => WasDisposed = true;
        }

        private sealed class CapturingExtractor : ILineContentExtractor
        {
            private readonly ulong _number;
            private readonly int _textStart;
            private readonly int _textLength;

            public int CallCount { get; private set; }
            public string? LastSpanAsString { get; private set; }

            public CapturingExtractor( ulong number, int textStart, int textLength )
            {
                _number = number;
                _textStart = textStart;
                _textLength = textLength;
            }

            public void Extract( ReadOnlySpan<char> span, out ulong number, out int textStart, out int textLength )
            {
                CallCount++;
                LastSpanAsString = span.ToString();

                number = _number;
                textStart = _textStart;
                textLength = _textLength;
            }
        }
    }
}
