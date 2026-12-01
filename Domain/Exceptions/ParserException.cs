using System;
using System.Collections.Generic;
using System.Text;

namespace Nt.Syntax.Exceptions
{
    public class ParserException(string message) : Exception($"The parser encountered an error. Please report this issue with the following information: {message}")
    {
    }
}
