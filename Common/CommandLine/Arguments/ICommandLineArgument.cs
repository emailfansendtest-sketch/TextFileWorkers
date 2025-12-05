
namespace Common.CommandLine.Arguments
{
    /// <summary>
    /// Represents one command-line argument (option/flag) that can match multiple names
    /// (e.g. "--output" and "-o") and apply a value to <see cref="GeneratorOptions"/>.
    /// </summary>
    public interface ICommandLineArgument<TOptions>
    {
        /// <summary>
        /// All CLI names (aliases) that map to this argument handler.
        /// </summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>
        /// Determines whether this argument expects an accompanying value token.
        /// If false, it is treated as a flag option.
        /// </summary>
        bool ExpectsValue { get; }

        /// <summary>
        /// Determines whether the application cannot start without this argument specified.
        /// </summary>
        bool IsRequired { get; }

        /// <summary>
        /// Applies the parsed CLI value (or null for flags) to the provided options instance.
        /// </summary>
        void Apply( string? value, TOptions options );
    }
}
