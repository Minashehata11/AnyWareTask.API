using AnyWareTask.Domain.Entities;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Order = AnyWareTask.Domain.Entities.Order;


namespace AnyWareTask.Infrastructure.RedisCacheService
 
{
    public class OrderCache : IOrdercache
    {
        private readonly IDatabase _database;
        private readonly ILogger<OrderCache> _logger;

        public OrderCache(IConnectionMultiplexer radis,ILogger<OrderCache> logger)
        {
            _database = radis.GetDatabase();
            _logger = logger;
        }
        public async Task<bool> DeleteOrderAsyncFromCache(int KeyId)
        {
            try
            {
              return  await _database.KeyDeleteAsync(KeyId.ToString());
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Redis Server is not running ");
                return false;
            }
        }

        public async Task<Order?> GetOrderAsyncFromCache(int KeyId)
        {
            try
            {
                var data = await _database.StringGetAsync(KeyId.ToString());

                if (data.IsNullOrEmpty)
                {
                    return null;
                }


                byte[] jsonBytes = (byte[])data;

                return System.Text.Json.JsonSerializer.Deserialize<Order>(jsonBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis Server is not running ");
                return null;
            }
        }

        public async Task<bool> SetOrderAsyncToCache(Order order)
        {
            try
            {
                return await _database.StringSetAsync(order.Id.ToString(), System.Text.Json.JsonSerializer.Serialize(order), TimeSpan.FromMinutes(5));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis Server is not running ");
                return false;
            }
        }



    }
}
