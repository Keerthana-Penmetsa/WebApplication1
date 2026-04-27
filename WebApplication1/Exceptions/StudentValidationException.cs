using System;

namespace WebApplication1.Exceptions

{

    public class StudentValidationException : Exception
    {

        public StudentValidationException(string message) : base(message)

        {

        }

    }

}