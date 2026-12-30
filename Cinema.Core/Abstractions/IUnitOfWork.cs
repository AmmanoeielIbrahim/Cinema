namespace Cinema.Core.Repos
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        IGenericRepo<TEntity> GetGenericRepo<TEntity>() where TEntity : class;
    }
}