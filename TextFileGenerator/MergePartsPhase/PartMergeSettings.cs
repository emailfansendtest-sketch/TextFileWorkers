using Microsoft.Extensions.Options;
using TextFileGenerator.Options;

namespace TextFileGenerator.MergePartsPhase
{
    /// <summary>
    /// Default implementation of <see cref="IPartMergeSettings"/> backed by <see cref="GeneratorOptions"/>.
    /// </summary>
    internal sealed class PartMergeSettings : IPartMergeSettings
    {
        private readonly GeneratorOptions _options;
        public PartMergeSettings( IOptions<GeneratorOptions> options ) => _options = options.Value;
        public int FileBufferChars => _options.FileBufferChars;
    }
}
