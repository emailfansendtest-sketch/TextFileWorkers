
namespace Common.CommandLine.Arguments
{
    /// <summary>
    /// Base class for command-line flag arguments (no value token) that mutate an options instance.
    /// </summary>
    /// <typeparam name="TOptions">Options type being configured.</typeparam>
    public abstract class CommandLineArgumentFlagBase<TOptions> : ICommandLineArgument<TOptions>
    {
        public CommandLineArgumentFlagBase( IReadOnlyList<string> names )
        {
            Names = names;
            NamesJoined = string.Join( "/", Names );
        }

        public IReadOnlyList<string> Names { get; }

        public bool ExpectsValue => false;

        public virtual bool IsRequired => false;

        public abstract void Apply( string? value, TOptions options );

        protected readonly string NamesJoined;
    }
}
