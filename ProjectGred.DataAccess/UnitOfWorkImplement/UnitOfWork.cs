using GredProject.DataAccess.Data.DbContexts;
using GredProject.DataAccess.Data.Models;
using GredProject.DataAccess.Repositories.Genaric;

namespace GredProject.DataAccess.UnitOfWorkImplement
{
    public class UnitOfWork(ApplicationDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public GenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;

            if (_repositories.ContainsKey(typeName))
                return (GenaricRepository<TEntity, TKey>)_repositories[typeName];
            else
            {
                var repository = new GenaricRepository<TEntity, TKey>(_dbContext);
                _repositories.Add(typeName, repository);
                return repository;
            }
        }

        public async Task<int> SaveChangesAsync() => await _dbContext.SaveChangesAsync();

        public void Dispose() => _dbContext.Dispose();

    }
}
