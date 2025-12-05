using Common.CommandLine.Arguments;
using Common.CommandLine.Exceptions;

namespace Common.CommandLine.Helpers
{
    /// <summary>
    /// Generic command-line parser that applies a set of registered argument handlers to an options object.
    /// Supports both "--key value" and "--key=value" forms.
    /// </summary>
    public static class CommandLineHelper
    {
        /// <summary>
        /// Parses command-line arguments using a registry of argument handlers and applies them to <paramref name="options"/>.
        /// Required arguments are determined by handlers where <c>IsRequired</c> is <c>true</c>.
        /// Supports both "--name value" and "--name=value" forms.
        /// </summary>
        public static void UpdateFromArgs<TOptions>( ref TOptions options, 
            IEnumerable<ICommandLineArgument<TOptions>> registry, 
            string[] args )
        {
            // Build name->handler lookup (OrdinalIgnoreCase)

            var handlersByName = GetHandlersByName( registry );

            var requiredArguments = new HashSet<ICommandLineArgument<TOptions>>(
                registry.Where( handler => handler.IsRequired ) );

            for(int i = 0; i < args.Length; i++)
            {
                var token = args[ i ];
                if(string.IsNullOrWhiteSpace( token ))
                {
                    continue;
                }

                TryExtractFromToken( token, out var key, out var valueFromEquals );

                if(!handlersByName.TryGetValue( key, out var handler ))
                {
                    throw new InvalidCommandLineArgumentsException( 
                        $"Unknown argument: {key}" );
                }

                string? value = valueFromEquals;

                if(handler.ExpectsValue)
                {
                    if(value == null)
                    {
                        if(i + 1 >= args.Length)
                        {
                            throw new InvalidCommandLineArgumentsException( 
                                $"Missing value for {key}" );
                        }
                        i++;
                        value = args[ i ];
                    }
                }

                if( handler.IsRequired )
                {
                    requiredArguments.Remove( handler );
                }    

                handler.Apply( value, options );
            }

            if( requiredArguments.Any() )
            {
                throw new InvalidCommandLineArgumentsException( 
                    $"Missing required arguments: { string.Join(", ", requiredArguments.Select( arg => string.Join( '/', arg.Names) ) ) }" );
            }
        }

        private static Dictionary<string, ICommandLineArgument<TOptions>> GetHandlersByName<TOptions>( 
            IEnumerable<ICommandLineArgument<TOptions>> registry)
        {
            var handlersByName = new Dictionary<string, ICommandLineArgument<TOptions>>( StringComparer.OrdinalIgnoreCase );

            foreach(var pair in registry.SelectMany( 
                handler => handler.Names.Select( 
                    name => new { Handler = handler, Name = name } ) ))
            {
                if(handlersByName.ContainsKey( pair.Name ))
                {
                    throw new InvalidCommandLineArgumentsException(
                        $"Duplicate CLI name registered: {pair.Name}" );
                }

                handlersByName.Add( pair.Name, pair.Handler );
            }
            return handlersByName;
        }

        private static void TryExtractFromToken( string token, out string key, out string? valueFromEquals )
        {
            // Support --key=value (and also -o=value)
            int eq = token.IndexOf( '=' );

            key = token;
            valueFromEquals = null;

            if(eq <= 0) // No '=' symbol
            {
                return;
            }
            key = token.Substring( 0, eq );
            valueFromEquals = token.Substring( eq + 1 );
        }
    }
}
