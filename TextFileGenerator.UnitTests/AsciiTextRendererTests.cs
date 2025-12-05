using Xunit;
using TextFileGenerator.Utilities.Generation;

namespace TextFileGenerator.UnitTests;

public class AsciiTextRendererTests
{
    [Fact]
    public void Fill_Produces_LowercaseAscii_Letters()
    {
        uint state = 123u;
        char[] buffer = new char[10_000];

        AsciiTextRenderer.Fill(ref state, buffer);

        for (int i = 0; i < buffer.Length; i++)
        {
            Assert.InRange(buffer[i], 'a', 'z');
        }
    }

    [Fact]
    public void Fill_Is_Deterministic_For_Same_Initial_State()
    {
        uint s1 = 42u;
        uint s2 = 42u;

        char[] a = new char[1024];
        char[] b = new char[1024];

        AsciiTextRenderer.Fill(ref s1, a);
        AsciiTextRenderer.Fill(ref s2, b);

        Assert.Equal(a, b);
    }
}
