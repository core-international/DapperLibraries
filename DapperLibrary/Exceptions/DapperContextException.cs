using System;

namespace DapperLibrary.Exceptions
{
    public class DapperContextException: Exception
    {
        public DapperContextException(Exception e) : base(e.Message, e)
        {
        }

        public DapperContextException(string? message) : base(message)
        {
        }

        public DapperContextException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
