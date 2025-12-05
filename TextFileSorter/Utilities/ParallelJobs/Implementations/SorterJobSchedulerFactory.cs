using Common.ParallelJobs.Implementations;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using TextFileSorter.Utilities.Setup;

namespace TextFileSorter.Utilities.ParallelJobs.Implementations
{
    /// <summary>
    /// Creates a <see cref="ParallelJobs.Interfaces.IJobScheduler{TJob}"/>.
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    /// <typeparam name="TSettings">Settings type providing degree of parallelism.</typeparam>
    internal class SorterJobSchedulerFactory<TJob, TSettings> : IJobSchedulerFactory<TJob>
        where TJob : class, IJob
        where TSettings : class, IRuntimeSettings
    {
        private readonly TSettings _settings;
        private readonly IJobRunnerFactory<TJob> _jobRunnerFactory;
        private readonly ILoggerFactory _loggerFactory;

        public SorterJobSchedulerFactory( TSettings settings,
            IJobRunnerFactory<TJob> jobRunnerFactory,
            ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _jobRunnerFactory = jobRunnerFactory;
            _loggerFactory = loggerFactory;
        }

        public IJobScheduler<TJob> Create( IJobQueue<TJob> jobQueue )
            => new JobScheduler<TJob>( 
                _settings.DegreeOfParallelism, 
                jobQueue, 
                _jobRunnerFactory, 
                _loggerFactory );
    }
}
