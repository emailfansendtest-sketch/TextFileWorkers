namespace Common.CommandLine.Exceptions
{
    /// <summary>
    /// Represents an error caused by invalid or inconsistent command-line arguments.
    /// </summary>
    /// <remarks>
    /// This exception is intended to carry a user-facing explanation that can be printed along with usage/help text.
    /// </remarks>
    public class InvalidCommandLineArgumentsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of <see cref="InvalidCommandLineArgumentsException"/>.
        /// </summary>
        /// <param name="message">A user-friendly message describing what is wrong with the provided arguments.</param>
        public InvalidCommandLineArgumentsException( string message ) : base( message ) 
        {
        }
    }
}
