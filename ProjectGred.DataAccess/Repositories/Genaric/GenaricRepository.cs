using GredProject.DataAccess.Data.DbContexts;
using GredProject.DataAccess.Data.Models;
using GredProject.DataAccess.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using System.Linq.Expressions;

namespace GredProject.DataAccess.Repositories.Genaric
{
    public class GenaricRepository<TEntity, TKey>(ApplicationDbContext _dbContext) : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync() => await _dbContext.Set<TEntity>().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(TKey id) => await _dbContext.Set<TEntity>().FindAsync(id);
        public async Task AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);


        public void Delete(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);

        public IQueryable<TEntity> GetTable()
        {
            return _dbContext.Set<TEntity>().AsQueryable();
        }



    }
}
