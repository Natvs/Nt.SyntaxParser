namespace Nt.Syntax.Exceptions
{
    public class UnregisteredTerminalException(string name, int line) : Exception($"Line {line}: Symbol {name} is not declared as a terminal")
    {
        public string Name { get; } = name;
        public int Line { get; } = line;
    }
}
