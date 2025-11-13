
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class ConfigSystemUtil : IConfigSystemUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;
        private const string CachePrefix = "SYSCONFIG_";

        public ConfigSystemUtil(IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<T?> GetAsync<T>(string key, T? defaultValue = default)
        {
            if (_cache.TryGetValue(CachePrefix + key, out T? cachedValue))
                return cachedValue;

            var repo = _unitOfWork.GetRepository<SystemConfig>().Entities;
            var config = await repo.FirstOrDefaultAsync(x => x.Key == key);
            if (config == null)
                return defaultValue;

            object? parsedValue = ParseValue(config.Value, config.ValueType);
            if (parsedValue is T typed)
            {
                _cache.Set(CachePrefix + key, typed, TimeSpan.FromMinutes(30));
                return typed;
            }

            return defaultValue;
        }

        public async Task SetAsync(string key, string value)
        {
            var repo = _unitOfWork.GetRepository<SystemConfig>();
            var config = await repo.Entities.FirstOrDefaultAsync(x => x.Key == key);
            if (config != null)
            {
                config.Value = value;
                await repo.UpdateAsync(config);
                await _unitOfWork.SaveAsync();
                _cache.Remove(CachePrefix + key);
            }
        }

        private object? ParseValue(string value, string valueType)
        {
            switch (valueType.ToLower())
            {
                case "int": return int.TryParse(value, out var i) ? i : null;
                case "bool": return bool.TryParse(value, out var b) ? b : null;
                case "decimal": return decimal.TryParse(value, out var d) ? d : null;
                case "datetime": return DateTime.TryParse(value, out var dt) ? dt : null;
                default: return value;
            }
        }
    }
}
