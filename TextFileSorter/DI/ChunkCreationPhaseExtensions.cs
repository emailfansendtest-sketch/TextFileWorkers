using Common.Memory;
using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using TextFileSorter.CreateChunksPhase.Implementations;
using TextFileSorter.CreateChunksPhase.Interfaces;
using TextFileSorter.CreateChunksPhase.Models;
using TextFileSorter.Utilities.ParallelJobs.Implementations;

namespace TextFileSorter.DI
{
    /// <summary>
    /// Registers services required for the chunk creation phase (phase 1).
    /// </summary>
    internal static class ChunkCreationPhaseExtensions
    {
        public static IServiceCollection AddChunkCreationPhase( this IServiceCollection services )
        {
            services.AddSingleton<ISorterChunkCreationPhaseSettings, SorterChunkCreationPhaseSettings>();

            services.AddSingleton<IRecordFactory, RecordFactory>();
            services.AddSingleton( FetchMemoryBufferPool );
            services.AddSingleton<IJobRunnerFactory<ChunkJob>, SorterChunkCreationJobRunnerFactory>();

            // IMPORTANT: queue & scheduler must be aligned lifetimes (same instance per phase execution).
            services.AddSingleton<IJobQueueFactory<ChunkJob>, SorterJobQueueFactory<ChunkJob, ISorterChunkCreationPhaseSettings>>();
            services.AddSingleton<IJobSchedulerFactory<ChunkJob>, SorterJobSchedulerFactory<ChunkJob, ISorterChunkCreationPhaseSettings>>();
            services.AddSingleton<ISorterChunkCreationPhaseRunner, SorterChunkCreationPhaseRunner>();

            return services;
        }

		private static IMemoryBufferPool FetchMemoryBufferPool(IServiceProvider serviceProvider )
        {
            var options = serviceProvider.GetRequiredService<IOptions<SorterOptions>>().Value;
            var maxPooledTextChars = options.MaxPooledTextChars;
			return new MemoryBufferPool( maxPooledTextChars );
		}
	}
}
