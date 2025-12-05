using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TextFileSorter.App;

namespace TextFileSorter
{
    /// <summary>
    /// Hosted background service that invokes <see cref="TextFileSorter.App.IExternalSorter"/> once and then stops the host.
    /// </summary>
    internal sealed class SortingWorker : BackgroundService
    {
        private readonly IExternalSorter _sorter;
        private readonly IHostApplicationLifetime _lifetime;
        private readonly ILogger<SortingWorker> _logger;

        public SortingWorker( IExternalSorter sorter, IHostApplicationLifetime lifetime, ILogger<SortingWorker> logger )
        {
            _sorter = sorter;
            _lifetime = lifetime;
            _logger = logger;
        }

        protected override async Task ExecuteAsync( CancellationToken stoppingToken )
        {
            try
            {
                await _sorter.SortAsync( stoppingToken ).ConfigureAwait( false );
                Environment.ExitCode = 0;
            }
            catch(OperationCanceledException)
            {
                Environment.ExitCode = 2;
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "Sorting failed." );
                Environment.ExitCode = 1;
            }
            finally
            {
                _lifetime.StopApplication();
            }
        }
    }
}
