namespace DomainLayer.Exceptions
{
    public sealed class ProductNotFoundException(int id) : NotFoundException($"Product With id {id} is not Found")
    {
    }
}
