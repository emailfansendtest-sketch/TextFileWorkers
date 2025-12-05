using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using Common.CommandLine.Exceptions;

using TextFileGenerator.CommandLine;
using TextFileGenerator.DI;
using TextFileGenerator.Options;


internal class Program
{
    public static async Task<int> Main( string[] args )
    {
        try
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath( AppContext.BaseDirectory ) // Set base path for JSON file discovery
                .AddJsonFile( "appsettings.json", optional: false, reloadOnChange: true )
                .Build();

            var host = Host.CreateDefaultBuilder( args )
                .ConfigureLogging( ( hostBuilderContext, loggingBuilder ) => loggingBuilder.AddLogging( configuration ) )
                .ConfigureServices( ( hostBuilderContext, services ) => services.AddTextFileGenerator( configuration, args ) )
                .Build();

            // Force all options creation now (and therefore PostConfigure parsing now)
            var _ = host.Services.GetRequiredService<IOptions<GeneratorOptions>>().Value;

            await host.RunAsync().ConfigureAwait( false );
        }
        catch(InvalidCommandLineArgumentsException ex)
        {
            if(!string.IsNullOrEmpty( ex.Message ))
            {
                Console.WriteLine( ex.Message );
            }
            Console.Error.WriteLine( GeneratorCommandLineArgumentsHelper.DescriptionBlock );
            Environment.Exit( 2 );
        }
        return Environment.ExitCode;
    }
}