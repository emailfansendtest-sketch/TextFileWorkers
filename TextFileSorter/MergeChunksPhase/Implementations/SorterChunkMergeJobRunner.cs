using Microsoft.Extensions.Logging;
using System.Diagnostics;

using Common.IO.Writers.Interfaces;
using TextFileSorter.MergeChunksPhase.Interfaces;
using TextFileSorter.MergeChunksPhase.Models;
using Common.ParallelJobs.Interfaces;

namespace TextFileSorter.MergeChunksPhase.Implementations
{
    /// <summary>
    /// Merges multiple sorted "run" files into a single sorted output run.
    /// </summary>
    /// <remarks>
    /// Implements a standard k-way merge:
    /// 1) Open a cursor for each input run and read its first key.
    /// 2) Put the current key of each run into a <see cref="PriorityQueue{TElement,TPriority}"/>.
    /// 3) Repeatedly dequeue the smallest key, write it, advance the corresponding cursor, and enqueue the new key.
    ///
    /// Ordering is defined by <see cref="ISorterChunkMergePhaseSettings.Comparer"/> (the comparer used by the priority queue).
    /// </remarks>
    internal class SorterChunkMergeJobRunner : IJobRunner<MergeJob>
    {
        private readonly ISorterChunkMergePhaseSettings _settings;
        private readonly ISortedEntityCursorFactory _cursorFactory;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly ILogger<SorterChunkMergeJobRunner> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SorterChunkMergeJobRunner"/> class.
        /// </summary>
        /// <param name="settings">Merge settings including the comparer used for ordering.</param>
        /// <param name="cursorFactory">Factory for creating cursors that iterate over sorted run files.</param>
        /// <param name="outputFileWriterFactory">Factory for creating a writer for the merged output run.</param>
        /// <param name="loggerFactory">Logger factory used to create a typed logger.</param>
        public SorterChunkMergeJobRunner( ISorterChunkMergePhaseSettings settings,
            ISortedEntityCursorFactory cursorFactory,
            IOutputFileWriterFactory outputFileWriterFactory,
            ILoggerFactory loggerFactory )
        {
            _settings = settings;
            _cursorFactory = cursorFactory;
            _outputFileWriterFactory = outputFileWriterFactory;
            _logger = loggerFactory.CreateLogger<SorterChunkMergeJobRunner>();
        }

        /// <summary>
        /// Executes a k-way merge for the provided job and writes the merged, sorted output run file.
        /// </summary>
        /// <param name="job">Merge job containing input runs and the output run path.</param>
        /// <returns>The output run path (<see cref="MergeJob.OutputRun"/>).</returns>
        /// <exception cref="Exception">Any exception thrown by cursor creation/iteration or file writing is rethrown.</exception>
        public string Run( MergeJob job )
        {
            var sw = Stopwatch.StartNew();

            _logger.LogInformation(
                "Merge job started. Inputs={InputsCount}, Output={OutputRun}.",
                job.InputRuns.Count,
                job.OutputRun );

            var groupRuns = job.InputRuns;
            var cursors = new ISortedEntityCursor[ groupRuns.Count ];
            var pq = new PriorityQueue<int, MergeKey>( _settings.Comparer );

            long written = 0;

            void ProcessCursor( int index )
            {
                var cur = cursors[ index ];
                if(cur != null! && cur.MoveNext())
                {
                    pq.Enqueue( index, cur.CurrentKey );
                }
                else
                {
                    cur?.Dispose();
                    cursors[ index ] = null!;
                }
            }

            try
            {
                using var writer =
                    _outputFileWriterFactory.Create( job.OutputRun );

                // Prime the priority queue with one item from each run.
                for( int i = 0; i < groupRuns.Count; i++ )
                {
                    cursors[ i ] = _cursorFactory.Create( groupRuns[ i ] );
                    ProcessCursor( i );
                }

                // Standard k-way merge: always emit the smallest current key and advance that cursor.
                while( pq.TryDequeue( out int runIndex, out var key ) )
                {
                    writer.WriteLine( key.Number, key.TextSpan );
                    written++;
                    ProcessCursor( runIndex );
                }

                sw.Stop();

                _logger.LogInformation(
                    "Merge job finished. Output={OutputRun}, LinesWritten={Written}, ElapsedMs={ElapsedMs}.",
                    job.OutputRun,
                    written,
                    sw.ElapsedMilliseconds );
            }
            catch(Exception ex)
            {
                _logger.LogError( ex, "Merge job failed. Output={OutputRun}.", job.OutputRun );
                throw;
            }
            finally
            {
                foreach(var c in cursors)
                    c?.Dispose();
            }

            return job.OutputRun;
        }
    }
}
