using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.Services.Services.CacheService
{
    public class CacheService : ICacheService
    {
        private readonly IDatabase _database;
        public CacheService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<string> GetCacheResponseAsync(string key)
        {
            var chachedResponse = await _database.StringGetAsync(key);
            if(chachedResponse.IsNullOrEmpty)
            {
                return null;
            }
            return chachedResponse.ToString() ;
        }

        public async Task SetCacheResponseAsync(string key, object response, TimeSpan timetoLive)
        {
            if (response is null)
                return ; 
            var option = new JsonSerializerOptions{PropertyNamingPolicy = JsonNamingPolicy.CamelCase};

            var serialisedResponse = JsonSerializer.Serialize(response, option);

            await _database.StringSetAsync(key, serialisedResponse, timetoLive);
        }
    }
}
