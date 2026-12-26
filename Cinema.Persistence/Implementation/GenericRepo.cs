using Cinema.Core.Abstractions.Specifications;

namespace Cinema.Persistence.Implementation
{
    public class GenericRepo<TEntity>(ApplicationDbContext _dbContext) : IGenericRepo<TEntity> where TEntity : class
    {
        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await _dbContext.AddAsync(entity, cancellationToken);

        public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
            => await _dbContext.AddRangeAsync(entities, cancellationToken);

        public void Delete(TEntity entity) => _dbContext.Remove(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withTracking = false, CancellationToken cancellationToken = default)
            => withTracking is true
                ? await _dbContext.Set<TEntity>().ToListAsync(cancellationToken)
                : await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

        public async Task<TEntity?> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().FindAsync([Id], cancellationToken);

        public void Update(TEntity entity) => _dbContext.Update(entity);

        #region Specifcations

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification, bool withTracking = false, CancellationToken cancellationToken = default)
        {
            var set = _dbContext.Set<TEntity>();
            return withTracking is true
                ? await SpecificationCreateQueries.CreateQuery(specification, set).ToListAsync(cancellationToken)
                : await SpecificationCreateQueries.CreateQuery(specification, set).AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity> specification, bool withTracking = true, CancellationToken cancellationToken = default)
        {
            var set = _dbContext.Set<TEntity>();
            var query = SpecificationCreateQueries.CreateQuery(specification, set);
            return withTracking
                ? await query.FirstOrDefaultAsync(cancellationToken)
                : await query.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> GetCountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
        {
            var set = _dbContext.Set<TEntity>();
            return await SpecificationCreateQueries.CreateQuery(specification, set).CountAsync(cancellationToken);
        }

        #endregion Specifcations
    }
}