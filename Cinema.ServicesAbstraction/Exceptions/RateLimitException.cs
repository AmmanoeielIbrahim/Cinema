namespace Cinema.ServicesAbstraction.Exceptions
{
    public class RateLimitException(string message) : Exception(message);
}
