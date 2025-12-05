using Common.CommandLine.Helpers;
using TextFileGenerator.Options;

namespace TextFileGenerator.CommandLine.Helpers
{
    /// <summary>
    /// Applies command-line overrides to <see cref="TextFileGenerator.Options.GeneratorOptions"/> and validates them.
    /// Intended to run after configuration binding.
    /// </summary>
    internal static class GeneratorCommandLineHelper
    {
        /// <summary>
        /// Parses generator settings from command-line arguments using a registry of argument handlers.
        /// Required arguments: --output/-o and --size/-s.
        /// Supports both "--name value" and "--name=value" forms.
        /// </summary>
        public static void UpdateFromArgs( ref GeneratorOptions options, string[] args )
        {
            CommandLineHelper.UpdateFromArgs( ref options, GeneratorCommandLineArgumentRegistry.CommandLineArguments, args );

            ApplyDefaultsAndValidate( options );
        }

        private static void ApplyDefaultsAndValidate( GeneratorOptions options )
        {
            if(string.IsNullOrWhiteSpace( options.OutputPath ))
            {
                throw new ArgumentException( 
                    "Missing required argument: --output/-o <path>." );
            }

            if(options.TargetSizeBytes <= 0)
            {
                throw new ArgumentException( 
                    "Missing or invalid required argument: --size/-s <bytes|1GB|500MiB>." );
            }

            if(options.DegreeOfParallelism <= 0)
            {
                options.DegreeOfParallelism = 1;
            }

            if(options.QueueCapacity <= 0)
            {
                options.QueueCapacity = 2 * options.DegreeOfParallelism;
            }

            if(options.FileBufferChars <= 0)
            {
                options.FileBufferChars = 64 * 1024;
            }

            if(options.TextChunkChars <= 0)
            {
                options.TextChunkChars = 16 * 1024;
            }

            if(options.MinTextLen < 0)
            {
                options.MinTextLen = 0;
            }

            if(options.MaxTextLen < options.MinTextLen)
            {
                options.MaxTextLen = options.MinTextLen;
            }

            options.DuplicateRate = Math.Clamp( options.DuplicateRate, 0, 1 );

            if(options.DuplicatePoolSize < 0)
            {
                options.DuplicatePoolSize = 0;
            }

            if(options.MaxNumber < options.MinNumber)
            {
                (options.MinNumber, options.MaxNumber) = (options.MaxNumber, options.MinNumber);
            }

            if(options.EnableVeryLongLines)
            {
                options.VeryLongLineRate = Math.Clamp( options.VeryLongLineRate, 0, 1 );

                if(options.VeryLongMinBytes < 0)
                {
                    options.VeryLongMinBytes = 0;
                }
                
                if(options.VeryLongMaxBytes < 0)
                {
                    options.VeryLongMaxBytes = 0;
                }

                if(options.VeryLongMaxBytes < options.VeryLongMinBytes)
                {
                    (options.VeryLongMinBytes, options.VeryLongMaxBytes) = 
                        (options.VeryLongMaxBytes, options.VeryLongMinBytes);
                }
            }

            if(string.IsNullOrWhiteSpace( options.TempBaseDirectory ))
                options.TempBaseDirectory = Path.GetTempPath();
        }
    }
}
