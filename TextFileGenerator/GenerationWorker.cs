using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using TextFileGenerator.App;

namespace TextFileGenerator
{
    /// <summary>
    /// Hosted-service wrapper that runs the generator and then stops the host with an appropriate exit code.
    /// </summary>
    internal sealed class GenerationWorker : BackgroundService
    {
        private readonly IExternalGenerator _generator;
        private readonly IHostApplicationLifetime _lifetime;
        private readonly ILogger<GenerationWorker> _logger;

        public GenerationWorker( IExternalGenerator generator, IHostApplicationLifetime lifetime, ILogger<GenerationWorker> logger )
        {
            _generator = generator;
            _lifetime = lifetime;
            _logger = logger;
        }

        protected override async Task ExecuteAsync( CancellationToken stoppingToken )
        {
            try
            {
                await _generator.GenerateAsync( stoppingToken ).ConfigureAwait( false );
                Environment.ExitCode = 0;
            }
            catch(OperationCanceledException)
            {
                Environment.ExitCode = 2;
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "Generation failed." );
                Environment.ExitCode = 1;
            }
            finally
            {
                _lifetime.StopApplication();
            }
        }
    }
}
