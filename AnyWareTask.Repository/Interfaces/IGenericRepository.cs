using AnyWareTask.Domain.Entities;


namespace AnyWareTask.Application.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T> GetById(int id);
        void AddEntity(T entity);
        void UpdateEntity(T entity);
        void DeleteEntity(T entity);


    }
}
