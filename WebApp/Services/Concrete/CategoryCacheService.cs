using System.Text.Json;
using StackExchange.Redis;
using WebApp.Models;
using WebApp.Services.Abstract;

namespace WebApp.Services.Concrete
{
    public class CategoryCacheService : ICategoryCacheService
    {
        private readonly IDatabase _redisDatabase;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryCacheService> _logger;
        private const string CacheKey = "categories_all";

        public CategoryCacheService(
            IDatabase redisDatabase,
            ICategoryService categoryService,
            ILogger<CategoryCacheService> logger)
        {
            _redisDatabase = redisDatabase;
            _categoryService = categoryService;
            _logger = logger;
        }

        public async Task<List<Category>?> GetCategoriesFromCacheAsync()
        {
            try
            {
                if (_redisDatabase == null)
                {
                    _logger.LogInformation("Redis database mevcut değil");
                    return null;
                }

                var cachedData = await _redisDatabase.StringGetAsync(CacheKey);
                if (!cachedData.HasValue || cachedData.IsNullOrEmpty)
                {
                    _logger.LogInformation("Kategori cache'de bulunamadı");
                    return null;
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
                };

                var categories = JsonSerializer.Deserialize<List<Category>>(cachedData!, options);
                
                if (categories != null)
                {
                    // İç içe yapıyı yeniden oluştur
                    BuildCategoryTree(categories);
                }
                
                _logger.LogInformation("Kategoriler cache'den getirildi. Toplam: {Count}", categories?.Count ?? 0);
                return categories;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache'den kategori okuma hatası: {Message}", ex.Message);
                return null;
            }
        }

        public async Task SetCategoriesToCacheAsync(List<Category> categories, TimeSpan? expiration = null)
        {
            try
            {
                if (_redisDatabase == null)
                {
                    _logger.LogInformation("Redis database mevcut değil, cache'e yazılamıyor");
                    return;
                }

                var jsonOptions = new JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                    WriteIndented = false
                };
                
                var jsonData = JsonSerializer.Serialize(categories, jsonOptions);
                
                // Varsayılan: 1 saat
                var ttl = expiration ?? TimeSpan.FromHours(1);

                await _redisDatabase.StringSetAsync(CacheKey, jsonData, ttl);
                _logger.LogInformation("Kategoriler cache'e kaydedildi. Toplam: {Count}, TTL: {TTL}", categories.Count, ttl);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache'e kategori yazma hatası: {Message}. Veriler cache olmadan kullanılacak.", ex.Message);
                // Cache'e yazılamazsa bile devam et, veriler memory'de kullanılabilir
            }
        }

        public async Task ClearCacheAsync()
        {
            try
            {
                if (_redisDatabase == null)
                {
                    _logger.LogInformation("Redis database mevcut değil, cache temizlenemiyor");
                    return;
                }

                await _redisDatabase.KeyDeleteAsync(CacheKey);
                _logger.LogInformation("Kategori cache temizlendi");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache temizleme hatası: {Message}. Devam ediliyor...", ex.Message);
                // Cache temizlenemezse bile devam et, yeni kategoriler oluşturulacak
            }
        }

        public async Task<List<Category>> GetOrSetCategoriesAsync()
        {
            try
            {
                var cachedCategories = await GetCategoriesFromCacheAsync();
                if (cachedCategories != null && cachedCategories.Any())
                {
                    return cachedCategories;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache'den okuma hatası: {Message}. Servisten veri alınacak.", ex.Message);
            }

            // Cache'de yoksa veya hata varsa, servisten al ve cache'e kaydetmeyi dene
            var categories = await _categoryService.GetAllCategoriesAsync();
            
            // Cache'e yazmayı dene ama başarısız olursa devam et
            try
            {
                await SetCategoriesToCacheAsync(categories);
            }
            catch
            {
                // Cache hatası olsa bile verileri döndür
                _logger.LogInformation("Kategoriler cache olmadan kullanılıyor. Toplam: {Count}", categories.Count);
            }
            
            return categories;
        }

        private void BuildCategoryTree(List<Category> categories)
        {
            var categoryDict = categories.ToDictionary(c => c.Id);

            foreach (var category in categories)
            {
                if (category.ParentCategoryId.HasValue && categoryDict.ContainsKey(category.ParentCategoryId.Value))
                {
                    category.ParentCategory = categoryDict[category.ParentCategoryId.Value];
                    category.ParentCategory.SubCategories.Add(category);
                }
            }
        }
    }
}

