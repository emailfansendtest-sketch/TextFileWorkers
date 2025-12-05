using Microsoft.Extensions.Logging;

using Common.IO.Writers.Interfaces;
using Common.Memory;
using Common.ParallelJobs.Interfaces;

using System.Globalization;
using TextFileGenerator.Options;
using TextFileGenerator.Utilities.Generation;

namespace TextFileGenerator.CreatePartsPhase
{
    /// <summary>
    /// Generates one part file by streaming lines to disk until the requested byte budget is met.
    /// </summary>
    internal sealed class PartGenerationJobRunner : IJobRunner<PartGenerationJob>
    {
        private readonly GeneratorOptions _options;
        private readonly ITextTokenSource _tokenSource;
        private readonly IOutputFileWriterFactory _outputFileWriterFactory;
        private readonly IMemoryBufferPool _memoryBufferPool;
        private readonly ILogger _logger;

        public PartGenerationJobRunner( GeneratorOptions options,
            ITextTokenSource tokenSource,
            IOutputFileWriterFactory outputFileWriterFactory,
            IMemoryBufferPool memoryBufferPool,
            ILogger logger )
        {
            _options = options;
            _tokenSource = tokenSource;
            _outputFileWriterFactory = outputFileWriterFactory;
            _memoryBufferPool = memoryBufferPool;
            _logger = logger;
        }

        public string Run( PartGenerationJob job )
        {
            char[] chunk = _memoryBufferPool.Lease( _options.TextChunkChars );
            try
            {
                using var writer = _outputFileWriterFactory.Create( job.OutputPath );

                long approxBytes = 0;
                long lines = 0;

                ReadOnlySpan<char> dotSpace = ". ";
                ReadOnlySpan<char> lf = "\n";
                ReadOnlySpan<char> crlf = "\r\n";
                var newline = _options.UseCrlf ? crlf : lf;

                Span<char> numBuf = stackalloc char[ 32 ];

                XorShift64Star rng = new XorShift64Star( job.Seed );

                while(approxBytes < job.TargetBytes)
                {
                    _tokenSource.NextLineGenerationParameters(
                        ref rng, out var number, out var textLenChars, out var textSeed );

                    if(!number.TryFormat( numBuf, out int digits, provider: CultureInfo.InvariantCulture ))
                    {
                        throw new InvalidOperationException( "Failed to format number." );
                    }

                    long lineBytes = digits + dotSpace.Length + (long)textLenChars + newline.Length;
                    if(lines > 0 && approxBytes + lineBytes > job.TargetBytes)
                    {
                        break;
                    }

                    writer.Write( numBuf.Slice( 0, digits ) );
                    writer.Write( dotSpace );

                    uint st = textSeed;
                    int remaining = textLenChars;
                    while(remaining > 0)
                    {
                        int n = Math.Min( remaining, chunk.Length );
                        var span = chunk.AsSpan( 0, n );
                        AsciiTextRenderer.Fill( ref st, span );
                        writer.Write( span );
                        remaining -= n;
                    }

                    writer.Write( newline );
                    approxBytes += lineBytes;
                    lines++;

                    if(_logger.IsEnabled( LogLevel.Debug ) && ( lines % 1_000_000 == 0 ))
                        _logger.LogDebug( "Part {Part} progress: lines={Lines}", job.PartIndex, lines );
                }

                _logger.LogInformation( "Generated part {PartIndex}: {Path} (lines≈{Lines})", job.PartIndex, job.OutputPath, lines );

                return job.OutputPath;
            }
            finally
            {
                _memoryBufferPool.Relinquish( chunk );
            }
        }
    }
}
