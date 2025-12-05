
using Common.CommandLine.Helpers;

namespace TextFileSorter.CommandLine.Helpers
{
    /// <summary>
    /// Applies command-line overrides to an existing <see cref="SorterOptions"/> instance.
    /// Intended to run after configuration/DI binding, using CLI as the final override layer.
    /// </summary>
    internal class SorterCommandLineHelper
    {
        /// <summary>
        /// Parses <paramref name="args"/> and applies recognized overrides to <paramref name="options"/>.
        /// Supports both "--key value" and "--key=value" forms.
        /// Unknown arguments cause an exception.
        /// </summary>
        public static void UpdateFromArgs( ref SorterOptions options, string[] args )
        {
            CommandLineHelper.UpdateFromArgs( ref options, SorterCommandLineArgumentRegistry.CommandLineArguments, args );

            NormalizeAndValidate( options );
        }

        private static void NormalizeAndValidate( SorterOptions options )
        {
            if(string.IsNullOrWhiteSpace( options.TempDirectory ))
            {
                options.TempDirectory = Path.GetTempPath();
            }

            if(options.MemoryLimitMb <= 0)
            {
                options.MemoryLimitMb = 512;
            }

            if(options.ShortLineCapacityChars < 0)
            {
                options.ShortLineCapacityChars = 0;
            }

            if(options.FileBufferChars <= 0)
            {
                options.FileBufferChars = 64 * 1024;
            }

            if(options.RecordCapacity <= 0)
            {
                options.RecordCapacity = 128 * 1024;
            }

            if(options.MaxMergeDegree <= 1)
            {
                options.MaxMergeDegree = 2;
            }

            if(options.MaxRetainedLongLineChars < 0)
            {
                options.MaxRetainedLongLineChars = 0;
            }

            if(options.MaxPooledTextChars < 0)
            {
                options.MaxPooledTextChars = 0;
            }

            if(options.CreateDegreeOfParallelism <= 0)
            {
                options.CreateDegreeOfParallelism = 
                    int.Max( 1, Environment.ProcessorCount - 1 );
            }

            if(options.CreateQueueCapacity <= 0)
            {
                options.CreateQueueCapacity =
                    2 * options.CreateDegreeOfParallelism;
            }

            if(options.MergeDegreeOfParallelism <= 0)
            {
                options.MergeDegreeOfParallelism = 
                    int.Max( 1, Environment.ProcessorCount - 1 );
            }

            if(options.MergeQueueCapacity <= 0)
            {
                options.MergeQueueCapacity = 
                    Math.Max( 4, options.MergeDegreeOfParallelism * 2 );
            }

            if(options.MaxMergeDegree > 64_000)
            {
                options.MaxMergeDegree = 64_000;
            }

            if(options.MaxPooledTextChars > options.MaxRetainedLongLineChars && options.MaxRetainedLongLineChars > 0)
            {
                options.MaxPooledTextChars = options.MaxRetainedLongLineChars;
            }
        }
    }
}
