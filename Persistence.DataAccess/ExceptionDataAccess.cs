namespace Persistence.DataAccess
{
    public class ExceptionDataAccess : Exception
    {
        public ExceptionDataAccess(string message) : base(message) { }
        public ExceptionDataAccess(string message, Exception inner)
            : base(message, inner) { }
    }
}
