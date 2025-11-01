using GredProject.DataAccess.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GredProject.DataAccess.IRepositories
{
    public interface IGenaricRepository<TEntity , TKey> where TEntity : BaseEntity<TKey>
    {
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        //Task<TEntity?> GetByIdAsync(ISpecifications<TEntity , TKey > specification);
        //Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specification);

    }
}
