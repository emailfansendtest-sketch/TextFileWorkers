#nullable enable
using System;
using TextFileSorter.Utilities.IO.Readers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.IO
{
    public sealed class InMemoryInputFileReader : IInputFileReader
    {
        private readonly string _content;
        private int _pos;

        public int Length { get; private set; }
        public bool Disposed { get; private set; }

        public InMemoryInputFileReader( string content )
        {
            _content = content ?? string.Empty;
            _pos = 0;
            Length = 0;
        }

        public bool Fill( char[] buffer )
        {
            if(Disposed) throw new ObjectDisposedException( nameof( InMemoryInputFileReader ) );

            if(_pos >= _content.Length)
            {
                Length = 0;
                return false;
            }

            int n = Math.Min( buffer.Length, _content.Length - _pos );
            _content.AsSpan( _pos, n ).CopyTo( buffer );
            _pos += n;
            Length = n;
            return true;
        }

        public void Dispose() => Disposed = true;
    }
}
