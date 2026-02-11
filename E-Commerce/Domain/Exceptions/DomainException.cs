namespace E_Commerce.Domain.Exceptions;

public class DomainException(
    string message) : Exception(message)
{
}
