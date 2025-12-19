namespace CozaStore.Helpers.Exceptions.Product
{
    public class NullProductException:Exception
    {
        public NullProductException():base("Element Null ola bilmez")
        {
        }

        public NullProductException(string? message) : base(message)
        {
        }
    }
}
