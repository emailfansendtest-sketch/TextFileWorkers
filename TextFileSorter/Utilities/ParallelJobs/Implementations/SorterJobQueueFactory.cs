using Microsoft.Extensions.Logging;

using Common.ParallelJobs.Interfaces;
using TextFileSorter.Utilities.Setup;
using Common.ParallelJobs.Implementations;

namespace TextFileSorter.Utilities.ParallelJobs.Implementations
{
    /// <summary>
    /// Creates a bounded <see cref="IJobQueue{TJob}"/> instances.
    /// </summary>
    /// <typeparam name="TJob">Job type.</typeparam>
    /// <typeparam name="TSettings">Settings type providing queue capacity.</typeparam>
    internal class SorterJobQueueFactory<TJob, TSettings> : IJobQueueFactory<TJob>
        where TJob : class, IJob
        where TSettings : class, IRuntimeSettings
    {
        private readonly TSettings _settings;
        private readonly ILoggerFactory _loggerFactory;

        /// <summary>
        /// Constructs new <see cref="SorterJobQueueFactory{TJob, TSettings}"/> instance.
        /// </summary>
        /// <param name="settings">Settings instance to be used to obtain the degree of parallelism.</param>
        /// <param name="loggerFactory">Generic logger factory.</param>
        public SorterJobQueueFactory( TSettings settings, ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _loggerFactory = loggerFactory;
        }

        public IJobQueue<TJob> Create()
            => new JobQueue<TJob>( _settings.QueueCapacity, _loggerFactory );
    }
}
