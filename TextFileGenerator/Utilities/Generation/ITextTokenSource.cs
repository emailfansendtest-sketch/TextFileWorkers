
namespace TextFileGenerator.Utilities.Generation
{
    /// <summary>
    /// Supplies parameters needed to generate one output line (number + text seed/length).
    /// The caller performs the actual rendering/writing without allocating large strings.
    /// </summary>
    public interface ITextTokenSource
    {
        /// <summary>
        /// Computes generation parameters for one output line.
        /// </summary>
        /// <param name="rng">RNG state to advance.</param>
        /// <param name="number">Generated number part.</param>
        /// <param name="textLenChars">Text length (in characters) to render.</param>
        /// <param name="textSeed">Seed used when rendering the text payload.</param>
        void NextLineGenerationParameters( ref XorShift64Star rng,
            out ulong number,
            out int textLenChars,
            out uint textSeed );
    }
}
