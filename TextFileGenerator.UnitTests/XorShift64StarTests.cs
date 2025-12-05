using TextFileGenerator.Utilities.Generation;

namespace TextFileGenerator.Tests;

public class XorShift64StarTests
{
    [Fact]
    public void Seed_Zero_Is_Remapped()
    {
        var rng = new XorShift64Star(0);
        // We can't see internal state, but we can assert it doesn't get stuck.
        ulong a = rng.NextU64();
        ulong b = rng.NextU64();
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void NextIntRange_Respects_Bounds_Even_If_Swapped()
    {
        var rng = new XorShift64Star(123);

        for (int i = 0; i < 10_000; i++)
        {
            int v = rng.NextIntRange(10, 5); // swapped
            Assert.InRange(v, 5, 10);
        }
    }

    [Fact]
    public void NextDoubleLessThan_Is_Always_In_Range()
    {
        var rng = new XorShift64Star(456);
        for (int i = 0; i < 50_000; i++)
        {
            Assert.True(rng.NextDoubleLessThan(1.0));
        }
    }

    [Fact]
    public void NextULongRange_Respects_Bounds_Even_If_Swapped()
    {
        var rng = new XorShift64Star(789);
        for (int i = 0; i < 10_000; i++)
        {
            ulong v = rng.NextULongRange(100, 10); // swapped
            Assert.InRange(v, 10UL, 100UL);
        }
    }

    [Fact]
    public void NextLongRange_Respects_Bounds_Even_If_Swapped()
    {
        var rng = new XorShift64Star(999);
        for (int i = 0; i < 10_000; i++)
        {
            long v = rng.NextLongRange(100, 10); // swapped
            Assert.InRange(v, 10L, 100L);
        }
    }
}
