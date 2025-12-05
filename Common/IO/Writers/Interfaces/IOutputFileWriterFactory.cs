namespace Common.IO.Writers.Interfaces
{
    /// <summary>
    /// Interface for factory that creates strongly-typed output writers configured with runtime settings.
    /// </summary>
    public interface IOutputFileWriterFactory
    {
        /// <summary>
        /// Creates a writer that writes to the specified path with the provided settings.
        /// </summary>
        IOutputFileWriter Create( string path );
    }
}