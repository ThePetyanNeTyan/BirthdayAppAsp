using StackExchange.Redis;

namespace BirthdayAppAsp.Redis
{
    public class RedisCacheService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly SemaphoreSlim mutex = new SemaphoreSlim(1, 1);

        public RedisCacheService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task SetAsync(string key, string value)
        {
            await mutex.WaitAsync();
            try
            {
                var db = _redis.GetDatabase();
                await db.StringSetAsync(key, value);
            }
            catch (RedisConnectionException e)
            {
                Console.WriteLine("ОНЕТ ОШИБКА");
            }
            finally
            {
                mutex.Release();
            }
        }

        public async Task<string> TryGetAsync(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                return await db.StringGetAsync(key);
            }
            catch (RedisConnectionException e)
            {
                Console.WriteLine("ОНЕТ ОШИБКА получения данных {e}", e);
            }

            return null;
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                var db = _redis.GetDatabase();
                await db.KeyDeleteAsync(key);
            }
            catch (RedisConnectionException e)
            {
                Console.WriteLine("ОНЕТ ОШИБКА удаления данных {e}", e);
            }
        }
    }
}