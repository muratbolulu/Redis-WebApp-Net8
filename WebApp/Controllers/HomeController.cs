using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Abstract;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICategoryCacheService _categoryCacheService;

    public HomeController(
        ILogger<HomeController> logger,
        ICategoryCacheService categoryCacheService)
    {
        _logger = logger;
        _categoryCacheService = categoryCacheService;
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
            _logger.LogError(ex, "Ana sayfa kategori listesi getirilirken hata oluştu");
            ViewBag.Error = "Kategoriler yüklenirken bir hata oluştu.";
            return View(new List<Category>());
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
            
            TempData["SuccessMessage"] = $"Yeni kategoriler oluşturuldu! Toplam {categories.Count} kategori.";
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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
