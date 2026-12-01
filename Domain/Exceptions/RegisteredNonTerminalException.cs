namespace Nt.Syntax.Exceptions
{
    public class RegisteredNonTerminalException : Exception
    {
        public string Name { get; }

        public RegisteredNonTerminalException(string name) : base($"Non terminal {name} is already registered")
        {
            Name = name;
        }

        public RegisteredNonTerminalException(string name, int line) : base($"Line {line}: Non terminal {name} is already registered")
        {
            Name = name;
        }
    }
}
