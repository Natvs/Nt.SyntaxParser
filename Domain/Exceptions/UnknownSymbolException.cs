namespace Nt.Syntax.Exceptions
{
    public class UnknownSymbolException(string name, int line) : Exception($"Line {line}: Symbol {name} is not declared. Unknown symbol.")
    {
        public string Name { get; } = name;
        public int Line { get; } = line;
    }
}
