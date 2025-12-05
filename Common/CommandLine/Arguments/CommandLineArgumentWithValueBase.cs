
namespace Common.CommandLine.Arguments
{
    /// <summary>
    /// Base class for command-line arguments that require a value token and apply it to an options instance.
    /// </summary>
    /// <typeparam name="TOptions">Options type being configured.</typeparam>
    public abstract class CommandLineArgumentWithValueBase<TOptions> : ICommandLineArgument<TOptions>
    {
        public CommandLineArgumentWithValueBase( IReadOnlyList<string> names )
        {
            Names = names;
            NamesJoined = string.Join( "/", Names );
        }

        public IReadOnlyList<string> Names { get; }

        public bool ExpectsValue => true;

        public virtual bool IsRequired => false;

        public void Apply( string? value, TOptions options )
        {
            var requiredValue = Require( value, NamesJoined );
            ApplyRequired( requiredValue, options );
        }

        protected readonly string NamesJoined;

        protected abstract void ApplyRequired( string requiredValue, TOptions options );

        private static string Require( string? value, string argNamesJoined )
            => string.IsNullOrWhiteSpace( value )
                ? throw new ArgumentException( $"Missing value for { argNamesJoined }" )
                : value;
    }
}
