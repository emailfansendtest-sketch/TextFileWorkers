using Common.ParallelJobs.Implementations;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TextFileGenerator.Options;

namespace TextFileGenerator.Utilities.ParallelJobs.Implementations
{
    internal sealed class GeneratorJobQueueFactory<TJob> : IJobQueueFactory<TJob>
        where TJob : class, IJob
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly GeneratorOptions _options;
        public GeneratorJobQueueFactory( IOptions<GeneratorOptions> options, ILoggerFactory loggerFactory )
        {
            _options = options.Value;
            _loggerFactory = loggerFactory;
        }

        public IJobQueue<TJob> Create()
        {
            return new JobQueue<TJob>( _options.QueueCapacity, _loggerFactory );
        }
    }
}
