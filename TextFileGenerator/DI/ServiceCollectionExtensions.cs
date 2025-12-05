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
    public static class ServiceCollectionExtensions
    {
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

        private static IMemoryBufferPool FetchMemoryBufferPool( IServiceProvider serviceProvider )
        {
            var options = serviceProvider.GetRequiredService<IOptions<GeneratorOptions>>().Value;
            var textChunkChars = options.TextChunkChars;
            return new MemoryBufferPool( textChunkChars );
        }
    }
}