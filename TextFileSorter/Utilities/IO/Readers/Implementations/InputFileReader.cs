using System.Text;
using TextFileSorter.Utilities.IO.Readers.Interfaces;

namespace TextFileSorter.Utilities.IO.Readers.Implementations
{
    /// <summary>
    /// File reader that exposes content in fixed-size blocks suitable for span-based parsing.
    /// </summary>
    public class InputFileReader : IInputFileReader
    {
        private readonly StreamReader _reader;
        private int _length;
        public int Length => _length;

        public InputFileReader( int fileBufferChars, Encoding encoding, string filePath )
        {
            var fileStream = new FileStream(
                path: filePath,
                mode: FileMode.Open,
                access: FileAccess.Read,
                share: FileShare.Read,
                bufferSize: fileBufferChars,
                options: FileOptions.SequentialScan );

            _reader = new StreamReader(
                stream: fileStream,
                encoding: encoding,
                detectEncodingFromByteOrderMarks: true,
                bufferSize: fileBufferChars,
                leaveOpen: false );
        }

        public bool Fill( char[] buffer )
        {
            _length = _reader.Read( buffer, 0, buffer.Length );
            return _length > 0;
        }

        public void Dispose()
        {
            _reader.Dispose();
        }
    }
}
