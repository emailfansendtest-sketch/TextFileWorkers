using Common.IO.Writers.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using TextFileSorter.App;
using TextFileSorter.CommandLine.Helpers;
using TextFileSorter.DI;
using TextFileSorter.Utilities.IO.Directories;
using TextFileSorter.Utilities.IO.Readers.Implementations;
using TextFileSorter.Utilities.IO.Readers.Interfaces;
using TextFileSorter.Utilities.IO.Writers;
using TextFileSorter.Utilities.LineBuffers.Implementations;
using TextFileSorter.Utilities.LineBuffers.Interfaces;
using TextFileSorter.Utilities.Records.Implementations;
using TextFileSorter.Utilities.Records.Interfaces;

namespace TextFileSorter.DependencyInjection
{
    /// <summary>
    /// Registers common utilities such as readers, writers, buffers, and job infrastructure.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTextFileSorter( this IServiceCollection services, IConfiguration configuration, string[] args )
        {
            services.AddOptions<SorterOptions>()
                .Bind( configuration.GetSection( SorterOptions.ConfigKey ) )
                .PostConfigure( options => SorterCommandLineHelper.UpdateFromArgs( ref options, args ) );

            // Directories
            services.AddSingleton<ISorterFileSystemLayout, SorterFileSystemLayout>();

            // Writers
            services.AddSingleton<IOutputFileWriterFactory, SorterOutputFileWriterFactory>();

            // Line buffers + pools
            services.AddSingleton<ISmallLineBufferFactory, SmallLineBufferFactory>();
            services.AddSingleton<ISmallLineBufferPool, SmallLineBufferPool>();
            services.AddSingleton<ILargeLineBufferFactory, LargeLineBufferFactory>();
            services.AddSingleton<ILargeLineBufferPool, LargeLineBufferPool>();
            services.AddSingleton<ILineBufferDepot, LineBufferDepot>();

            // Readers
            services.AddSingleton<IChunkedLineReconstructorFactory, ChunkedLineReconstructorFactory>();
            services.AddSingleton<ILineReaderFactory, SpanLineReaderFactory>();

            // Parsing/extraction
            services.AddSingleton<ILineContentExtractor, LineContentExtractor>();

            // ----- Phase 1: create runs -----
            services.AddChunkCreationPhase();

            // ----- Phase 2: merge runs -----
            services.AddChunkMergePhase();

            // Orchestration
            services.AddSingleton<IExternalSorter, ExternalSorter>();
            services.AddHostedService<SortingWorker>();

            return services;
        }
    }
}
