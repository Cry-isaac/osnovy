using System;

namespace DeliveryApp.Data
{
    public sealed class DataAccessException : Exception
    {
        public DataAccessException(string message)
            : base(message)
        {
        }
    }
}
