#nullable enable
using System;
using System.Collections.Generic;
using Common.IO.Writers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.IO
{
    public sealed class CapturingOutputFileWriter : IOutputFileWriter
    {
        public sealed record WriteRecord( ulong Number, string Text );

        public List<WriteRecord> Writes { get; } = new();
        public bool WasDisposed { get; private set; }

        /// <summary>0-based index; throw when writing this entry.</summary>
        public int? ThrowOnWriteIndex { get; set; }

        public void WriteLine( ulong number, ReadOnlySpan<char> textBuffer )
        {
            int index = Writes.Count;
            if(ThrowOnWriteIndex.HasValue && index == ThrowOnWriteIndex.Value)
                throw new InvalidOperationException( "Write boom" );

            Writes.Add( new WriteRecord( number, textBuffer.ToString() ) );
        }

        // Not used by most tests; keep explicit so failures are obvious.
        public void Write( ReadOnlySpan<char> buffer ) => throw new NotSupportedException();
        public void WriteLineEnd() => throw new NotSupportedException();

        public void Dispose() => WasDisposed = true;
    }
}
