using E_Commerce.Domain.Common;
using System.Linq.Expressions;

namespace E_Commerce.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey>where TEntity : BaseEntity<TKey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Remove(TEntity entity);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default,params Expression<Func<TEntity, object>>[] includes);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity,TKey>Spec,CancellationToken ct = default,params Expression<Func<TEntity, object>>[] includes);
        Task<TEntity?> GetByIdAsync(TKey Id,CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
        Task<int> CountAsync(ISpecifications<TEntity, TKey> Spec, CancellationToken ct = default);
        
    }
}
