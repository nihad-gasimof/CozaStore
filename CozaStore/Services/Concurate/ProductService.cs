using CozaStore.Models;
using CozaStore.Repository.Abstract;
using CozaStore.Services.Abstract;

namespace CozaStore.Services.Concurate
{
    public class ProductService : IProductService
    {
        IProductRepository _rep;
        public ProductService(IProductRepository rep)
        {
            _rep = rep;
        }
        public Task<Product> AddAsync(Product product)
        {
            return _rep.AddAsync(product);
        }
    }
}
