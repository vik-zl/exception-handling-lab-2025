using System;

namespace lab5_part2
{
    public class PasswordComplexityException : Exception
    {
        public PasswordComplexityException() { }

        public PasswordComplexityException(string message) : base(message) { }

        public PasswordComplexityException(string message, Exception innerException) : base(message, innerException) { }
    }
}