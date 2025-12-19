namespace CozaStore.Helpers.Exceptions.Product
{
    public class NotFoundException:Exception
    {
        public NotFoundException():base("Product tapilmadi")
        {
        }
        public NotFoundException(string? message) : base(message)
        {
        }
    }
}
