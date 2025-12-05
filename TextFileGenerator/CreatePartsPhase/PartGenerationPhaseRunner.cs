using Microsoft.Extensions.Logging;
using Common.ParallelJobs.Interfaces;
using TextFileGenerator.Utilities.IO;
using TextFileGenerator.Options;
using Microsoft.Extensions.Options;

namespace TextFileGenerator.CreatePartsPhase
{
    /// <summary>
    /// Runs phase 1 by scheduling part-generation jobs onto a bounded job queue.
    /// </summary>
    internal sealed class PartGenerationPhaseRunner : IPartGenerationPhaseRunner
    {
        private readonly GeneratorOptions _options;
        private readonly IGeneratorFileSystemLayout _ws;
        private readonly IJobQueueFactory<PartGenerationJob> _queueFactory;
        private readonly IJobSchedulerFactory<PartGenerationJob> _schedulerFactory;
        private readonly ILogger<PartGenerationPhaseRunner> _logger;

        public PartGenerationPhaseRunner(
            IOptions<GeneratorOptions> options,
            IGeneratorFileSystemLayout ws,
            IJobQueueFactory<PartGenerationJob> queueFactory,
            IJobSchedulerFactory<PartGenerationJob> schedulerFactory,
            ILogger<PartGenerationPhaseRunner> logger )
        {
            _options = options.Value;
            _ws = ws;
            _queueFactory = queueFactory;
            _schedulerFactory = schedulerFactory;
            _logger = logger;
        }

        public async Task<IEnumerable<string>> RunAsync( CancellationToken ct )
        {
            if(_options.TargetSizeBytes <= 0)
            {
                return Array.Empty<string>();
            }

            var jobs = CreateJobs();

            var queue = _queueFactory.Create();
            var scheduler = _schedulerFactory.Create( queue );
            scheduler.PerformScheduling( ct );

            foreach(var j in jobs)
            {
                await queue.EnqueueAsync( j, ct ).ConfigureAwait( false );
            }

            queue.Complete();
            await scheduler.CompleteAsync().ConfigureAwait( false );

            // stable order
            var paths = jobs.Select( j => j.OutputPath ).OrderBy( p => p, StringComparer.Ordinal ).ToArray();
            _logger.LogInformation( "Created {Count} part files.", paths.Length );
            return paths;
        }

        private ICollection<PartGenerationJob> CreateJobs()
        {
            int parts = _options.DegreeOfParallelism;
            long per = _options.TargetSizeBytes / parts;
            long remainder = _options.TargetSizeBytes % parts;

            var jobs = new List<PartGenerationJob>( parts );
            for(int i = 0; i < parts; i++)
            {
                long target = per + ( i == parts - 1 ? remainder : 0 );
                if(target <= 0)
                {
                    continue;
                }

                jobs.Add( new PartGenerationJob
                {
                    PartIndex = i,
                    OutputPath = _ws.CreatePartPath( i ),
                    TargetBytes = target,
                    Seed = MixSeed( _options.Seed, (uint)i )
                } );
            }
            return jobs;
        }

        private static ulong MixSeed( ulong baseSeed, uint partIndex )
        {
            ulong z = baseSeed + 0x9E3779B97F4A7C15UL + ( (ulong)partIndex << 1 );
            z = ( z ^ ( z >> 30 ) ) * 0xBF58476D1CE4E5B9UL;
            z = ( z ^ ( z >> 27 ) ) * 0x94D049BB133111EBUL;
            return z ^ ( z >> 31 );
        }
    }
}
