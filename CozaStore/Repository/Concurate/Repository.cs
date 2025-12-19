using CozaStore.Base;
using CozaStore.DAL;
using CozaStore.Helpers.Exceptions;
using CozaStore.Helpers.Exceptions.Product;
using CozaStore.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CozaStore.Repository.Concurate
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity, new()
    {
        CozaStoreDb _context;
        public Repository(CozaStoreDb context)
        {
            _context = context;
        }
        public DbSet<TEntity> Table => _context.Set<TEntity>();

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            if (entity == null)
            {
                throw new NullProductException();
            }
           await Table.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<List<TEntity>> GetAll()
        {
            return await Table.ToListAsync();
        }

        public async Task<TEntity> GetById(string id)
        {
         
            var entity =  Table.AsNoTracking().FirstOrDefault(x=>x.Id.ToString() == id);
            if (entity == null)
            {
                throw new NotFoundException("Element tapilmadi");
            }
            return entity;
        }
    }
}
