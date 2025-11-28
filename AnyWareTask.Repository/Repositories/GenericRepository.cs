using AnyWareTask.Application.Interfaces;
using AnyWareTask.Domain.Entities;
using AnyWareTask.Domain.OrderDbContext;
using Microsoft.EntityFrameworkCore;


namespace AnyWareTask.Application.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationDbContext _orderDbContext;

        public GenericRepository(ApplicationDbContext orderDbContext)
        {
            _orderDbContext = orderDbContext;
        }

        public void AddEntity(T entity)
        => _orderDbContext.Set<T>().Add(entity);

        public void DeleteEntity(T entity)
        => _orderDbContext.Set<T>().Remove(entity);

        public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _orderDbContext.Set<T>().ToListAsync();

        public async Task<T> GetById(int id)
         => await _orderDbContext.Set<T>().FindAsync(id);

        public void UpdateEntity(T entity)
         => _orderDbContext.Set<T>().Update(entity);
       
    }
}
