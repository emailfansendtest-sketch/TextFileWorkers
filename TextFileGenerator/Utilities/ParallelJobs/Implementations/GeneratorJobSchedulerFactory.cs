using Common.ParallelJobs.Implementations;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using TextFileGenerator.Options;

namespace TextFileGenerator.Utilities.ParallelJobs.Implementations
{
    /// <summary>
    /// Creates job schedulers for executing jobs from a queue with the configured degree of parallelism.
    /// </summary>
    internal sealed class GeneratorJobSchedulerFactory<TJob> : IJobSchedulerFactory<TJob>
        where TJob : class, IJob
    {
        private readonly GeneratorOptions _options;
        private readonly IJobRunnerFactory<TJob> _runnerFactory;
        private readonly ILoggerFactory _loggerFactory;

        public GeneratorJobSchedulerFactory( IOptions<GeneratorOptions> options,
            IJobRunnerFactory<TJob> runnerFactory,
            ILoggerFactory loggerFactory )
        {
            _options = options.Value;
            _runnerFactory = runnerFactory;
            _loggerFactory = loggerFactory;
        }

        public IJobScheduler<TJob> Create( IJobQueue<TJob> queue )
        {
            return new JobScheduler<TJob>( _options.DegreeOfParallelism,
                queue,
                _runnerFactory,
                _loggerFactory );
        }
    }
}
