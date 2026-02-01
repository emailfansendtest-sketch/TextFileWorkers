using Common.ParallelJobs.Implementations;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.Logging;
using TextFileSorter.Utilities.Setup;

namespace TextFileSorter.Utilities.ParallelJobs.Implementations
{
    /// <summary>
    /// Creates a <see cref="IJobScheduler{TJob}"/> instances.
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

        /// <summary>
        /// Constructs new <see cref="SorterJobSchedulerFactory{TJob, TSettings}"/> instance.
        /// </summary>
        /// <param name="settings">Settings instance to be used to obtain the degree of parallelism.</param>
        /// <param name="jobRunnerFactory">Job runner factory instance.</param>
        /// <param name="loggerFactory">Generic logger factory.</param>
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
