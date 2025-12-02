using WebApp.Models;

namespace WebApp.Services.Abstract
{
    public interface ICategoryCacheService
    {
        Task<List<Category>?> GetCategoriesFromCacheAsync();
        Task SetCategoriesToCacheAsync(List<Category> categories, TimeSpan? expiration = null);
        Task ClearCacheAsync();
        Task<List<Category>> GetOrSetCategoriesAsync();
    }
}

