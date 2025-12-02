using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Abstract;

namespace WebApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryCacheService _categoryCacheService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(
            ICategoryCacheService categoryCacheService,
            ILogger<CategoryController> logger)
        {
            _categoryCacheService = categoryCacheService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var categories = await _categoryCacheService.GetOrSetCategoriesAsync();
                var rootCategories = categories.Where(c => c.ParentCategoryId == null).ToList();
                
                ViewBag.TotalCategories = categories.Count;
                return View(rootCategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategori listesi getirilirken hata oluştu");
                ViewBag.Error = "Kategoriler yüklenirken bir hata oluştu.";
                return View(new List<Category>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var categories = await _categoryCacheService.GetOrSetCategoriesAsync();
                var category = categories.FirstOrDefault(c => c.Id == id);

                if (category == null)
                {
                    return NotFound();
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Kategori detayı getirilirken hata oluştu. Id: {Id}", id);
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefreshCache()
        {
            try
            {
                _logger.LogInformation("Cache yenileme işlemi başlatıldı");
                
                // Cache'i temizle (hata olsa bile devam et)
                await _categoryCacheService.ClearCacheAsync();
                
                // Yeni kategorileri oluştur ve cache'e kaydetmeyi dene
                var categories = await _categoryCacheService.GetOrSetCategoriesAsync();
                
                TempData["SuccessMessage"] = $"Yeni kategoriler oluşturuldu! Toplam {categories.Count} kategori. (Not: Redis bağlantısı yoksa cache kullanılamıyor olabilir)";
                _logger.LogInformation("Cache yenileme işlemi tamamlandı. {Count} kategori oluşturuldu", categories.Count);
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache yenileme sırasında hata oluştu: {Message}", ex.Message);
                
                // Kullanıcı dostu hata mesajı
                var errorMessage = ex.Message.Contains("timeout") || ex.Message.Contains("UnableToConnect")
                    ? "Redis sunucusuna bağlanılamıyor. Lütfen bağlantı ayarlarını kontrol edin. Uygulama cache olmadan çalışmaya devam edecek."
                    : $"Bir hata oluştu: {ex.Message}";
                
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

