using AnyWareTask.Application.Interfaces;
using AnyWareTask.Domain.Entities;
using AnyWareTask.Domain.OrderDbContext;
using System.Collections;

namespace AnyWareTask.Application.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable _respositories;
        private readonly ApplicationDbContext _orderDbContext;

        public UnitOfWork(ApplicationDbContext orderDbContext)
        {
            _respositories = new Hashtable();
            _orderDbContext = orderDbContext;
        }

        public async Task<int> CompleteAsync()
        => await _orderDbContext.SaveChangesAsync();

       
        public async ValueTask DisposeAsync()
        => await _orderDbContext.DisposeAsync();

        public IGenericRepository<Tentity> Repository<Tentity>() where Tentity : BaseEntity
        {

            var type = typeof(Tentity).Name; //product //address
            if (!_respositories.ContainsKey(type))
            {
                var Repository = new GenericRepository<Tentity>(_orderDbContext);
                _respositories.Add(type, Repository);
            }
            return (IGenericRepository<Tentity>)_respositories[type];
        }
    }
}
