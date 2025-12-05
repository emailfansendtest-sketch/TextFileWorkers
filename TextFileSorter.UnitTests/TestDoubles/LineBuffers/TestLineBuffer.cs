#nullable enable
using System;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.LineBuffers
{
    public sealed class TestLineBuffer : ILineBuffer
    {
        public char[] Buffer { get; }
        public int Length { get; set; }

        public int RelinquishCount { get; private set; }
        public bool WasRelinquished => RelinquishCount > 0;

        public TestLineBuffer( string content )
        {
            Buffer = content.ToCharArray();
            Length = Buffer.Length;
        }

        public static TestLineBuffer FromString( string s ) => new( s );

        public ReadOnlySpan<char> AsSpan() => Buffer.AsSpan( 0, Length );

        public void Reset() => Length = 0;

        public void Relinquish() => RelinquishCount++;

        public override string ToString() => AsSpan().ToString();
    }
}
