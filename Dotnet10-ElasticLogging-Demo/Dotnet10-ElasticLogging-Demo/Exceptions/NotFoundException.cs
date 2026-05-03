namespace Dotnet10_ElasticLogging_Demo.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
