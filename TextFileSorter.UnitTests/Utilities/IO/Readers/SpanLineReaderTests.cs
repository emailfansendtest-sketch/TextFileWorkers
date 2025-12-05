using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.UnitTests.TestDoubles.Factories;
using TextFileSorter.UnitTests.TestDoubles.IO;
using TextFileSorter.UnitTests.TestDoubles.LineBuffers;
using TextFileSorter.Utilities.IO.Readers.Implementations;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.Utilities.IO.Readers
{
    public sealed class SpanLineReaderTests
    {
        [Fact]
        public void TryReadLine_ShortLines_UsesDepot_AndTrimsCr()
        {
            var input = new InMemoryInputFileReader( "a\r\nb\n" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            using var reader = new SpanLineReader(
                fileBufferChars: 64,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            Assert.True( reader.TryReadLine( out var line1 ) );
            Assert.Equal( "a", line1!.AsSpan().ToString() );
            line1.Relinquish();

            Assert.True( reader.TryReadLine( out var line2 ) );
            Assert.Equal( "b", line2!.AsSpan().ToString() );
            line2.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Equal( new[] { "a", "b" }, depot.LeasedLines );

            Assert.Equal( 0, reconstructor.AppendChunkCalls );
            Assert.Equal( 2, reconstructor.TryCompleteLineCalls );   // called for each '\n'
            Assert.Equal( 1, reconstructor.TryCompleteAtEofCalls );  // last call hits EOF
        }

        [Fact]
        public void TryReadLine_LongLineSplitAcrossBuffers_UsesReconstructor_AndDoesNotUseDepot()
        {
            // buffer=4 forces split: "hell" + "o wo" + "rld\n"
            var input = new InMemoryInputFileReader( "hello world\n" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            using var reader = new SpanLineReader(
                fileBufferChars: 4,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "hello world", line!.AsSpan().ToString() );
            line.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines ); // must come from reconstructor, not depot
            Assert.Equal( 2, reconstructor.AppendChunkCalls );
            Assert.Equal( 1, reconstructor.TryCompleteLineCalls );
            Assert.Equal( 1, reconstructor.TryCompleteAtEofCalls ); // the final "no more data" attempt
        }

        [Fact]
        public void TryReadLine_LongLine_NewlineInSeparateBuffer_CompletesWithEmptyTail()
        {
            // buffer=3 forces: "abc" + "def" + "\n"
            var input = new InMemoryInputFileReader( "abcdef\n" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            using var reader = new SpanLineReader(
                fileBufferChars: 3,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "abcdef", line!.AsSpan().ToString() );
            line.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines );
            Assert.Equal( 2, reconstructor.AppendChunkCalls );
            Assert.Equal( 1, reconstructor.TryCompleteLineCalls );
            Assert.True( reconstructor.SawEmptyTailBeforeNewline );
        }

        [Fact]
        public void TryReadLine_LongLine_CrlfAcrossBoundary_IsTrimmedByReconstructor()
        {
            // buffer=3 forces: "abc" + "\r\n"
            var input = new InMemoryInputFileReader( "abc\r\n" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            using var reader = new SpanLineReader(
                fileBufferChars: 3,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "abc", line!.AsSpan().ToString() ); // '\r' must be removed by reconstructor path
            line.Relinquish();

            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines );
            Assert.Equal( 1, reconstructor.AppendChunkCalls );
            Assert.Equal( 1, reconstructor.TryCompleteLineCalls );
        }

        [Fact]
        public void TryReadLine_Eof_ReturnsUnterminatedLongLineFromReconstructor()
        {
            // buffer=4 forces: "abcd" + "e" + EOF (no '\n')
            var input = new InMemoryInputFileReader( "abcde" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            using var reader = new SpanLineReader(
                fileBufferChars: 4,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            Assert.True( reader.TryReadLine( out var line ) );
            Assert.Equal( "abcde", line!.AsSpan().ToString() );
            line.Relinquish();

            // next call: true EOF with no pending reconstructor state
            Assert.False( reader.TryReadLine( out _ ) );

            Assert.Empty( depot.LeasedLines );
            Assert.Equal( 2, reconstructor.AppendChunkCalls );
            Assert.Equal( 0, reconstructor.TryCompleteLineCalls );
            Assert.Equal( 2, reconstructor.TryCompleteAtEofCalls ); // one returns the line, next returns false
        }

        [Fact]
        public void Dispose_AbandonsReconstructor_AndDisposesInputReader()
        {
            var input = new InMemoryInputFileReader( "x" );
            var depot = new CapturingLineBufferDepot();
            var reconstructor = new RecordingReconstructor();
            var factory = new SingleReconstructorFactory( reconstructor );

            var reader = new SpanLineReader(
                fileBufferChars: 8,
                inputFileReader: input,
                lineBufferRepository: depot,
                reconstructorFactory: factory );

            reader.Dispose();

            Assert.Equal( 1, reconstructor.AbandonCalls );
            Assert.True( input.Disposed );
        }

        // ------------------------
        // Test doubles / fakes
        // ------------------------

        private sealed class CapturingLineBufferDepot : ILineBufferDepot
        {
            public List<string> LeasedLines { get; } = new();

            public ILineBuffer Lease( ReadOnlySpan<char> lineSpan )
            {
                var s = lineSpan.ToString();
                LeasedLines.Add( s );
                return new TestLineBuffer( s );
            }
        }

        private sealed class RecordingReconstructor : IChunkedLineReconstructor
        {
            private readonly StringBuilder _sb = new();

            public int AppendChunkCalls { get; private set; }
            public int TryCompleteLineCalls { get; private set; }
            public int TryCompleteAtEofCalls { get; private set; }
            public int AbandonCalls { get; private set; }
            public bool SawEmptyTailBeforeNewline { get; private set; }

            public void AppendChunk( ReadOnlySpan<char> chunk )
            {
                AppendChunkCalls++;
                _sb.Append( chunk );
            }

            public bool TryCompleteLine( ReadOnlySpan<char> tailBeforeNewline, out ILargeLineBuffer? rebuilt )
            {
                TryCompleteLineCalls++;

                if(tailBeforeNewline.Length == 0)
                    SawEmptyTailBeforeNewline = true;

                if(_sb.Length == 0)
                {
                    rebuilt = null;
                    return false; // not assembling
                }

                if(tailBeforeNewline.Length > 0)
                    _sb.Append( tailBeforeNewline );

                // match ChunkedLineReconstructor behavior: trim trailing '\r'
                if(_sb.Length > 0 && _sb[ ^1 ] == '\r')
                    _sb.Length -= 1;

                rebuilt = new TestLargeLineBuffer( _sb.ToString() );
                _sb.Clear();
                return true;
            }

            public bool TryCompleteAtEof( out ILargeLineBuffer? line )
            {
                TryCompleteAtEofCalls++;

                if(_sb.Length == 0)
                {
                    line = null;
                    return false;
                }

                if(_sb.Length > 0 && _sb[ ^1 ] == '\r')
                    _sb.Length -= 1;

                line = new TestLargeLineBuffer( _sb.ToString() );
                _sb.Clear();
                return true;
            }

            public void Abandon()
            {
                AbandonCalls++;
                _sb.Clear();
            }
        }
    }
}
