using WebApp.Models;

namespace WebApp.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<List<Category>> GetRootCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<List<Category>> GetSubCategoriesAsync(int parentId);
        Task<List<Category>> GenerateRandomCategoriesAsync();
    }
}

