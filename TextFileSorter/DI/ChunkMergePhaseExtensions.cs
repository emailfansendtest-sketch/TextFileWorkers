using Common.ParallelJobs.Interfaces;
using Microsoft.Extensions.DependencyInjection;

using TextFileSorter.MergeChunksPhase.Implementations;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.Utilities.ParallelJobs.Implementations;

namespace TextFileSorter.DI
{
    /// <summary>
    /// Registers services required for the merge phase (phase 2).
    /// </summary>
    internal static class ChunkMergePhaseExtensions
    {
        public static IServiceCollection AddChunkMergePhase( this IServiceCollection services )
        {
            services.AddSingleton<ISorterChunkMergePhaseSettings, SorterChunkMergePhaseSettings>();

            services.AddSingleton<ISortedEntityCursorFactory, SortedEntityCursorFactory>();
            services.AddSingleton<IJobRunnerFactory<MergeJob>, SorterChunkMergeJobRunnerFactory>();

            // “Per-pass scope” merge runner below will create scopes for these:
            services.AddSingleton<IJobQueueFactory<MergeJob>, SorterJobQueueFactory<MergeJob, ISorterChunkMergePhaseSettings>>();
            services.AddSingleton<IJobSchedulerFactory<MergeJob>, SorterJobSchedulerFactory<MergeJob, ISorterChunkMergePhaseSettings>>();
            services.AddSingleton<ISorterChunkMergePhaseRunner, SorterChunkMergePhaseRunner>();

            return services;
        }
    }
}
