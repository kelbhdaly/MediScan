using GredProject.DataAccess.Data.Models;
using GredProject.DataAccess.Repositories.Genaric;

namespace GredProject.DataAccess.UnitOfWorkImplement
{
    public interface IUnitOfWork : IDisposable
    {
        GenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity :BaseEntity<TKey>;
        Task<int> SaveChangesAsync();
    }
}
