using System;

namespace lab5_part2
{    public class PasswordComplexityException : Exception
    {
        public PasswordComplexityException(string message) : base(message)
        {
        }
    }
}
