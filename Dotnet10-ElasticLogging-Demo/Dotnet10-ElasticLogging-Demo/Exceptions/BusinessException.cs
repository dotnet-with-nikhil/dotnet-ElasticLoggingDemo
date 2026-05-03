namespace Dotnet10_ElasticLogging_Demo.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
