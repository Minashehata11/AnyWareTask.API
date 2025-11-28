using AnyWareTask.Domain.Entities;

namespace AnyWareTask.Infrastructure.RedisCacheService
{
    public interface IOrdercache
    {
        public Task<Order> GetOrderAsyncFromCache(int KeyId);
        public Task<bool> SetOrderAsyncToCache(Order order);
        public Task<bool> DeleteOrderAsyncFromCache(int KeyId);
    }
}
