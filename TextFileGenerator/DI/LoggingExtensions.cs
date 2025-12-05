using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace TextFileGenerator.DI
{
    internal static class LoggingExtensions
    {
        /// <summary>
        /// Extension methods for registering logging configuration and filters.
        /// </summary>
        public static ILoggingBuilder AddLogging( this ILoggingBuilder loggingBuilder, IConfiguration configuration )
        {
            loggingBuilder.ClearProviders();

            loggingBuilder.SetMinimumLevel( LogLevel.Trace );

            var nLogLoggingConfiguration =
                new NLogLoggingConfiguration(
                    configuration.GetSection( "NLog" )
                );
            loggingBuilder.AddNLog( nLogLoggingConfiguration );

            return loggingBuilder;
        }
    }
}
