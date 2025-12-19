using CozaStore.DAL;
using CozaStore.Models;
using CozaStore.Repository.Abstract;

namespace CozaStore.Repository.Concurate
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(CozaStoreDb context) : base(context)
        {
        }
    }
}
