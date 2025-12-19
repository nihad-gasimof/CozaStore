using CozaStore.Models;
using CozaStore.Repository.Abstract;

namespace CozaStore.Services.Abstract
{
    public interface IProductService
    {
         Task<Product> AddAsync(Product product);
    }
}
