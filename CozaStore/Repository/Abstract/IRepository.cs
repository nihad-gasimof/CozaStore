using CozaStore.Base;
using CozaStore.DAL;
using Microsoft.EntityFrameworkCore;

namespace CozaStore.Repository.Abstract
{
    public interface IRepository<TEntity> where TEntity : BaseEntity, new()
    {

        DbSet<TEntity> Table { get; }
        public Task<TEntity> GetById(string Id);
        public Task< List<TEntity>> GetAll();
        public Task<TEntity> AddAsync(TEntity entity);


    }
}
