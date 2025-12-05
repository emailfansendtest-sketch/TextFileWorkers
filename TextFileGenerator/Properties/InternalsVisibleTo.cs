using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo( "TextFileGenerator.UnitTests" )]
// Needed by Moq/Castle when mocking internal types (harmless even if not strictly required)
[assembly: InternalsVisibleTo( "DynamicProxyGenAssembly2" )]