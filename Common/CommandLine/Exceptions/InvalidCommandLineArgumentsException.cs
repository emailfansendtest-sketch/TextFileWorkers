namespace Common.CommandLine.Exceptions
{
    public class InvalidCommandLineArgumentsException : Exception
    {
        public InvalidCommandLineArgumentsException( string message ) : base( message ) 
        {
        }
    }
}
