using AnyWareTask.Domain.Entities;


namespace AnyWareTask.Application.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        Task<int> CompleteAsync();
       

    }
}
