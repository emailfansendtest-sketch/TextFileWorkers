using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextFileSorter.Utilities.LineBuffers.Interfaces;

namespace TextFileSorter.UnitTests.TestDoubles.LineBuffers
{
    internal sealed class CapturingLineBufferDepot : ILineBufferDepot
    {
        public List<string> LeasedLines { get; } = new();

        public ILineBuffer Lease( ReadOnlySpan<char> lineSpan )
        {
            var s = lineSpan.ToString();
            LeasedLines.Add( s );
            return new TestLineBuffer( s );
        }
    }
}
