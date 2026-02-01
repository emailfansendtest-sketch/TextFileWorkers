using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Common.IO.Writers.Interfaces;
using Common.Memory;
using Common.ParallelJobs.Interfaces;
using TextFileGenerator.App;
using TextFileGenerator.CommandLine.Helpers;
using TextFileGenerator.CreatePartsPhase;
using TextFileGenerator.MergePartsPhase;
using TextFileGenerator.Options;
using TextFileGenerator.Utilities.Generation;
using TextFileGenerator.Utilities.IO;
using TextFileGenerator.Utilities.ParallelJobs.Implementations;

namespace TextFileGenerator.DI
{
    /// <summary>
    /// DI composition root for the text file generator application.
    /// </summary>
    /// <remarks>
    /// Registers:
    /// - Options binding and command-line overrides
    /// - Filesystem layout and writer abstractions
    /// - Memory buffer pool used for efficient text generation
    /// - Phase runners (part generation + part merge)
    /// - Orchestrator and hosted worker
    /// </remarks>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all services required to run the generator application.
        /// </summary>
        /// <param name="services">Service collection.</param>
        /// <param name="configuration">Configuration root used to bind generator options.</param>
        /// <param name="args">Command-line arguments used to override bound options.</param>
        /// <returns>The same <paramref name="services"/> instance for chaining.</returns>
        public static IServiceCollection AddTextFileGenerator( this IServiceCollection services, IConfiguration configuration, string[] args )
        {
            services.AddOptions<GeneratorOptions>()
                .Bind( configuration.GetSection( GeneratorOptions.ConfigKey ) )
                .PostConfigure( options => GeneratorCommandLineHelper.UpdateFromArgs( ref options, args ) );

            // Workspace / filesystem
            services.AddSingleton<IGeneratorFileSystemLayout, GeneratorFileSystemLayout>();
            services.AddSingleton<IOutputFileWriterFactory, GeneratorOutputFileWriterFactory>();
            services.AddSingleton( FetchMemoryBufferPool );

            // Generation primitives
            services.AddSingleton<ITextTokenSource, DuplicateTextTokenSource>();

            // Phase 1
            services.AddSingleton<IJobRunnerFactory<PartGenerationJob>, PartGenerationJobRunnerFactory>();
            services.AddSingleton<IJobQueueFactory<PartGenerationJob>, GeneratorJobQueueFactory<PartGenerationJob>>();
            services.AddSingleton<IJobSchedulerFactory<PartGenerationJob>, GeneratorJobSchedulerFactory<PartGenerationJob>>();
            services.AddSingleton<IPartGenerationPhaseRunner, PartGenerationPhaseRunner>();

            // Phase 2
            services.AddSingleton<IPartMergeSettings, PartMergeSettings>();
            services.AddSingleton<IPartMergePhaseRunner, PartMergePhaseRunner>();

            // Orchestrator
            services.AddSingleton<IExternalGenerator, ExternalGenerator>();

            // Worker
            services.AddHostedService<GenerationWorker>();

            return services;
        }

        /// <summary>
        /// Creates the shared <see cref="IMemoryBufferPool"/> instance used to allocate reusable character buffers
        /// for generated text chunks.
        /// </summary>
        /// <remarks>
        /// The pool size is derived from <see cref="GeneratorOptions.TextChunkChars"/>.
        /// </remarks>
        private static IMemoryBufferPool FetchMemoryBufferPool( IServiceProvider serviceProvider )
        {
            var options = serviceProvider.GetRequiredService<IOptions<GeneratorOptions>>().Value;
            var textChunkChars = options.TextChunkChars;
            return new MemoryBufferPool( textChunkChars );
        }
    }
}