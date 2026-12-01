namespace Nt.Syntax.Exceptions
{

    public class RegisteredTerminalException : Exception
    {
        public string Name { get; }
        public int Line { get; private set; } = -1;

        public RegisteredTerminalException(string name) : base($"Terminal {name} is already registered")
        {
            Name = name;
        }

        public RegisteredTerminalException(string name, int line) : base($"Line {line}: Terminal {name} is already registered")
        {
            Name = name;
            Line = line;
        }
    }
}
