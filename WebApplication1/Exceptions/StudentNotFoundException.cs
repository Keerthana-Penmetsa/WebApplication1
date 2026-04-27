using System;

namespace WebApplication1.Exceptions

{

    public class StudentNotFoundException : Exception
    {

        public StudentNotFoundException(string message) : base(message)

        {

        }

    }

}