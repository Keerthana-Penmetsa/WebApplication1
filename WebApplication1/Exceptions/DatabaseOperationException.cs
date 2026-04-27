using System;

namespace WebApplication1.Exceptions

{

    public class DatabaseOperationException : Exception
    {

        public DatabaseOperationException(string message) : base(message)

        {

        }

    }

}