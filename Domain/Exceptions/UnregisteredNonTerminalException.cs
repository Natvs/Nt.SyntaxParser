namespace Nt.Syntax.Exceptions
{

    public class UnregisteredNonTerminalException(string name, int line) : Exception($" Line {line}: Symbol {name} is not declared as non terminal")
    {
        public string Name { get; } = name;
        public int Line { get; } = line;
    }
}
