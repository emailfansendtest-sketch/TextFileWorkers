using Common.ParallelJobs.Interfaces;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using TextFileSorter.Utilities.IO.Directories;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Performs the multi-pass merge over run files using a job queue and scheduler.
    /// </summary>
    internal class SorterChunkMergePhaseRunner : ISorterChunkMergePhaseRunner
    {
        private readonly ISorterChunkMergePhaseSettings _settings;
        private readonly IJobQueueFactory<MergeJob> _jobQueueFactory;
        private readonly IJobSchedulerFactory<MergeJob> _jobSchedulerFactory;
        private readonly ISorterFileSystemLayout _intermediateRunWorkspace;

        public SorterChunkMergePhaseRunner( ISorterChunkMergePhaseSettings settings,
            IJobQueueFactory<MergeJob> jobQueueFactory,
            IJobSchedulerFactory<MergeJob> jobSchedulerFactory,
            ISorterFileSystemLayout intermediateRunWorkspace )
        {
            _settings = settings;
            _jobQueueFactory = jobQueueFactory;
            _jobSchedulerFactory = jobSchedulerFactory;
            _intermediateRunWorkspace = intermediateRunWorkspace;
        }

        public async Task<string> RunAsync( List<string> previousPhaseRuns,
            CancellationToken ct )
        {
            if( previousPhaseRuns == null || previousPhaseRuns.Count == 0 )
            {
                throw new InvalidOperationException( "No runs were created." );
            }

            if( previousPhaseRuns.Count == 1 )
            {
                return previousPhaseRuns.First();
            }

            int pass = 0;
            var currentRuns = previousPhaseRuns;

            while(currentRuns.Count > 1)
            {
                pass++;

                var jobs = CreatePassJobs( currentRuns, pass );

                var queue = _jobQueueFactory.Create();
                var scheduler = _jobSchedulerFactory.Create( queue );
            
                try
                {
					scheduler.PerformScheduling( ct );

					foreach(var job in jobs)
                        await queue.EnqueueAsync( job, ct );
                }
                finally
                {
                    queue.Complete();
                    await scheduler.CompleteAsync();
                }

                var nextRuns = ( scheduler.JobResults ?? Array.Empty<string>() ).ToList();
                if(nextRuns.Count != jobs.Count)
                {
                    throw new InvalidOperationException( $"Merge pass {pass} expected {jobs.Count} outputs, got {nextRuns.Count}." );
                }

                _intermediateRunWorkspace.DeleteFiles( currentRuns );

                currentRuns = nextRuns;
            }
            return currentRuns.First();
        }

        private List<MergeJob> CreatePassJobs( List<string> runs, int pass )
        {
            // Create merge jobs for this pass (group runs by MaxMergeDegree)
            var listCapacity = ( runs.Count + _settings.MaxMergeDegree - 1 ) / _settings.MaxMergeDegree;
            var jobs = new List<MergeJob>( listCapacity );
            for(int i = 0; i < runs.Count; i += _settings.MaxMergeDegree)
            {
                int count = Math.Min( _settings.MaxMergeDegree, runs.Count - i );
                var group = runs.GetRange( i, count );

                string outRun = Path.Combine( _settings.TempDirectory, $"merge_p{pass}_{Guid.NewGuid():N}.txt" );
                jobs.Add( new MergeJob { InputRuns = group, OutputRun = outRun } );
            }
            return jobs;
        }
    }
}
