using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Common.IO.Writers.Interfaces;
using Common.Memory;
using Common.ParallelJobs.Interfaces;
using TextFileGenerator.Options;
using TextFileGenerator.Utilities.Generation;

namespace TextFileGenerator.CreatePartsPhase
{
    /// <summary>
    /// Creates <see cref="PartGenerationJobRunner"/> instances for the job scheduler.
    /// </summary>
    internal sealed class PartGenerationJobRunnerFactory : IJobRunnerFactory<PartGenerationJob>
    {
        private readonly GeneratorOptions _options;
        private readonly ITextTokenSource _tokens;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly IMemoryBufferPool _memoryBufferPool;
        private readonly ILoggerFactory _loggerFactory;

        public PartGenerationJobRunnerFactory(
            IOptions<GeneratorOptions> options,
            ITextTokenSource tokens,
            IOutputFileWriterFactory outputFileWriterFactory,
            IMemoryBufferPool memoryBufferPool,
            ILoggerFactory loggerFactory )
        {
            _options = options.Value;
            _tokens = tokens;
            _outputFileWriterFactory = outputFileWriterFactory;
            _memoryBufferPool = memoryBufferPool;
            _loggerFactory = loggerFactory;
        }

        public IJobRunner<PartGenerationJob> Create()
            => new PartGenerationJobRunner( _options,
                _tokens,
                _outputFileWriterFactory,
                _memoryBufferPool,
                _loggerFactory.CreateLogger<PartGenerationJobRunner>() );
    }
}
