using Common.CommandLine.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using TextFileSorter.CommandLine;
using TextFileSorter.DependencyInjection;
using TextFileSorter.DI;

namespace TextFileSorter
{
    internal static class Program
    {
        public static async Task<int> Main( string[] args )
        {
			try
			{
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath( AppContext.BaseDirectory ) // Set base path for JSON file discovery
                    .AddJsonFile( "appsettings.json", optional: false, reloadOnChange: true )
                    .Build();

                using var host = Host.CreateDefaultBuilder( args )
					.ConfigureLogging( ( hostBuilderContext, loggingBuilder ) => loggingBuilder.AddLogging( configuration ) )
					.ConfigureServices( (hostBuilderContext, services ) => services.AddTextFileSorter( configuration, args ) )
					.Build();

				// Force all options creation now (and therefore PostConfigure parsing now)
				// This call is necessary so that the user received the sensible feedback in case of any problems with arguments.
				var _ = host.Services.GetRequiredService<IOptions<SorterOptions>>().Value;

				await host.RunAsync().ConfigureAwait( false );
				return Environment.ExitCode;
			}
			catch(InvalidCommandLineArgumentsException ex)
			{
				if(!string.IsNullOrEmpty( ex.Message ))
				{
					Console.WriteLine( ex.Message );
				}
				Console.Error.WriteLine( SorterCommandLineDescriptionHelper.DescriptionBlock );
				Environment.Exit( 2 );
			}
			return Environment.ExitCode;
		}
	}
}
