using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Core.Repos
{
    public interface IGenericRepo<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default);

        Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false, CancellationToken cancellationToken = default);

        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

        void Update(TEntity entity);

        void Delete(TEntity entity);

        #region Specification

        Task<TEntity?> GetByIdAsync(ISpecification<TEntity> specification, bool withTracking = true, CancellationToken cancellationToken = default);

        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification, bool withTracking = false, CancellationToken cancellationToken = default);

        Task<int> GetCountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

        #endregion Specification
    }
}