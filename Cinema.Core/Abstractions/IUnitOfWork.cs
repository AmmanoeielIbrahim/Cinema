namespace Cinema.Core.Repos
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();

        IGenericRepo<TEntity> GetGenericRepo<TEntity>() where TEntity : class;
    }
}