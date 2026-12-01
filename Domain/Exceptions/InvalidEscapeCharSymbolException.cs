namespace Nt.Syntax.Exceptions
{
    public class InvalidEscapeCharSymbolException(string name, int line): Exception($"Line {line}: Invalid escape character {name}")
    {
        public string Name { get; } = name;
        public int Line { get; } = line;
    }
}
