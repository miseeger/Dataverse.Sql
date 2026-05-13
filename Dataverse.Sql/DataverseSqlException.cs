using System;
namespace Dataverse.Sql
{
    public class DataverseSqlException : Exception
    {
        public DataverseSqlException(string message) : base(message)
        {
        }

        public DataverseSqlException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
