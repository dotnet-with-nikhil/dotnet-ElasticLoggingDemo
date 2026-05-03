namespace Dotnet10_ElasticLogging_Demo.Exceptions
{
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
