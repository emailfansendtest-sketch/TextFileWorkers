namespace Common.IO.Writers.Interfaces
{
    /// <summary>
    /// Writes line-based output for numbers and buffered text.
    /// </summary>
    /// <typeparam name="TWritable">Value type written as a line.</typeparam>
    public interface IOutputFileWriter : IDisposable
    {
        /// <summary>
        /// Writes dot-and-space separated number and text as one line to the output.
        /// </summary>
        void WriteLine( ulong number, ReadOnlySpan<char> textBuffer );

        /// <summary>
        /// Writes chunk of the line to the output.
        /// </summary>
		void Write( ReadOnlySpan<char> buffer );

		/// <summary>
		/// Writes end-of-line characters to the output.
		/// </summary>
		void WriteLineEnd( );
	}
}