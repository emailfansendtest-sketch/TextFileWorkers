namespace Common.IO.Writers.Interfaces
{
    /// <summary>
    /// Writes line-based output for numbers and buffered text.
    /// </summary>
    public interface IOutputFileWriter : IDisposable
    {
        /// <summary>
        /// Writes dot-and-space separated number and text as one line to the output.
        /// </summary>
        /// <param name="number">The number to be written before dot-and-space.</param>
        /// <param name="textBuffer">The buffer with the text to be written after dot-and-space.</param>
        void WriteLine( ulong number, ReadOnlySpan<char> textBuffer );

        /// <summary>
        /// Writes chunk of the line to the output.
        /// </summary>
        /// <param name="buffer">The buffer with the text to be written.</param>
		void Write( ReadOnlySpan<char> buffer );

		/// <summary>
		/// Writes end-of-line characters to the output.
		/// </summary>
		void WriteLineEnd( );
	}
}