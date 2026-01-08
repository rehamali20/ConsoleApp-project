using System;

namespace ConsoleApp_project
{
    class InvalidInputException : Exception
    {
        public InvalidInputException(string message) : base(message) { }
    }

    class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message) { }
    }
}