using Common.IO.Writers.Interfaces;
using System.Text;

namespace Common.IO.Writers.Implementations
{
    /// <summary>
    /// Buffered file writer for the sorter output format: "Number. Text" + configurable line ending.
    /// </summary>
    public class OutputFileWriter : IOutputFileWriter
    {
		private static readonly char[] _lf = [ '\n' ];
		private static readonly char[] _crlf = ['\r', '\n' ];

        private readonly StreamWriter _writer;
		private readonly char[] _endLineChars;

		public OutputFileWriter( string filePath, int bufferChars, Encoding encoding, bool useCrlf ) 
        {
            var fileStream = new FileStream( filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferChars,
                FileOptions.SequentialScan );

            _writer = new StreamWriter(
                stream: fileStream,
                encoding: encoding,
				bufferSize: bufferChars,
				leaveOpen: false );

			_endLineChars = useCrlf ? _crlf : _lf;
		}

        public void WriteLine( ulong number, ReadOnlySpan<char> textBuffer )
        {
            _writer.Write( number );
            _writer.Write( ". " );
            _writer.Write( textBuffer );
            WriteLineEnd();
        }

		public void Write( ReadOnlySpan<char> buffer )
        {
            _writer.Write( buffer );
        }

		public void Dispose()
        {
			_writer.Dispose();
        }

		public void WriteLineEnd()
        {
            _writer.Write( _endLineChars );
        }

	}
}
