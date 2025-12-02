using WebApp.Models;
using WebApp.Services.Abstract;

namespace WebApp.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly ILogger<CategoryService> _logger;
        private static readonly Random _random = new Random();
        private static readonly string[] _mainCategories = new[]
        {
            "Emlak", "Vasıta", "Yedek Parça, Aksesuar, Donanım", "İkinci El ve Sıfır Alışveriş",
            "İş Makineleri & Sanayi", "Ustalar ve Hizmetler", "Özel Ders Verenler", "İş İlanları",
            "Hayvanlar Alemi", "Yedek Parça", "Elektronik", "Ev ve Bahçe"
        };

        private static readonly Dictionary<string, string> _categoryIcons = new()
        {
            { "Emlak", "🏠" },
            { "Vasıta", "🚗" },
            { "Yedek Parça, Aksesuar, Donanım", "🔧" },
            { "İkinci El ve Sıfır Alışveriş", "🛒" },
            { "İş Makineleri & Sanayi", "🏭" },
            { "Ustalar ve Hizmetler", "👷" },
            { "Özel Ders Verenler", "📚" },
            { "İş İlanları", "💼" },
            { "Hayvanlar Alemi", "🐾" },
            { "Yedek Parça", "⚙️" },
            { "Elektronik", "📱" },
            { "Ev ve Bahçe", "🌳" }
        };

        private static readonly Dictionary<string, string[]> _subCategories = new()
        {
            { "Emlak", new[] { "Konut", "İş Yeri", "Arsa", "Turizm İşletme", "Devre Mülk", "Bina", "Projeler" } },
            { "Vasıta", new[] { "Otomobil", "Motosiklet", "Kamyon", "Minibüs", "Otobüs", "Kamyonet", "Traktör", "Diğer" } },
            { "Yedek Parça, Aksesuar, Donanım", new[] { "Otomotiv Yedek Parça", "Aksesuar", "Donanım", "Lastik & Jant", "Motor & Şanzıman", "Elektrik & Elektronik" } },
            { "İkinci El ve Sıfır Alışveriş", new[] { "Elektronik", "Bilgisayar", "Telefon", "Tablet", "Fotoğraf & Kamera", "Ev & Yaşam", "Giyim & Aksesuar" } },
            { "İş Makineleri & Sanayi", new[] { "İş Makineleri", "Tarım Makineleri", "Sanayi", "Elektrik & Enerji", "İnşaat & Yapı", "İmalat & Endüstri" } },
            { "Ustalar ve Hizmetler", new[] { "Tadilat & Dekorasyon", "Temizlik", "Nakliyat", "Elektrik & Tesisat", "Boyama & Badana", "Tesisat & Su Tesisatı" } },
            { "Özel Ders Verenler", new[] { "Matematik", "Fizik", "Kimya", "İngilizce", "Müzik", "Resim", "Spor", "Yazılım" } },
            { "İş İlanları", new[] { "İnsan Kaynakları", "Satış & Pazarlama", "Muhasebe & Finans", "Bilişim & Teknoloji", "Eğitim", "Sağlık", "Mühendislik" } },
            { "Hayvanlar Alemi", new[] { "Köpek", "Kedi", "Kuş", "Balık", "Tavşan", "Hamster", "Diğer Evcil Hayvanlar", "Hayvan Aksesuarları" } },
            { "Yedek Parça", new[] { "Otomotiv", "Elektronik", "Beyaz Eşya", "Bilgisayar", "Telefon", "Diğer" } },
            { "Elektronik", new[] { "Bilgisayar", "Telefon", "Tablet", "TV & Ses Sistemleri", "Fotoğraf & Kamera", "Oyun Konsolları", "Diğer" } },
            { "Ev ve Bahçe", new[] { "Mobilya", "Dekorasyon", "Bahçe", "Mutfak Gereçleri", "Banyo", "Aydınlatma", "Halı & Kilim" } }
        };

        private static readonly Dictionary<string, string[]> _thirdLevelCategories = new()
        {
            { "Konut", new[] { "Satılık Daire", "Kiralık Daire", "Satılık Villa", "Kiralık Villa", "Satılık Müstakil", "Kiralık Müstakil" } },
            { "Otomobil", new[] { "Binek Araç", "Ticari Araç", "SUV", "Hatchback", "Sedan", "Station Wagon", "Coupe", "Cabrio" } },
            { "Elektronik", new[] { "Laptop", "Masaüstü Bilgisayar", "Monitör", "Yazıcı", "Klavye & Mouse", "Kulaklık", "Hoparlör" } },
            { "Telefon", new[] { "iPhone", "Samsung", "Xiaomi", "Huawei", "Oppo", "Diğer Markalar", "Aksesuar" } },
            { "Tadilat & Dekorasyon", new[] { "Boyama", "Döşeme", "Tadilat", "Dekorasyon", "Mobilya Montajı", "Duvar Kağıdı" } },
            { "Matematik", new[] { "İlkokul", "Ortaokul", "Lise", "Üniversite", "YKS Hazırlık", "KPSS", "ALES" } },
            { "Köpek", new[] { "Golden Retriever", "Labrador", "Alman Kurdu", "Bulldog", "Poodle", "Chihuahua", "Diğer Irklar" } },
            { "Bilgisayar", new[] { "Laptop", "Masaüstü", "Tablet", "Monitör", "Yazıcı", "Klavye", "Mouse", "Webcam" } }
        };

        public CategoryService(ILogger<CategoryService> logger)
        {
            _logger = logger;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await GenerateRandomCategoriesAsync();
        }

        public async Task<List<Category>> GetRootCategoriesAsync()
        {
            var allCategories = await GenerateRandomCategoriesAsync();
            return allCategories.Where(c => c.ParentCategoryId == null).ToList();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            var allCategories = await GenerateRandomCategoriesAsync();
            return allCategories.FirstOrDefault(c => c.Id == id);
        }

        public async Task<List<Category>> GetSubCategoriesAsync(int parentId)
        {
            var allCategories = await GenerateRandomCategoriesAsync();
            return allCategories.Where(c => c.ParentCategoryId == parentId).ToList();
        }

        public async Task<List<Category>> GenerateRandomCategoriesAsync()
        {
            await Task.Delay(1); // Simüle edilmiş async işlem

            var categories = new List<Category>();
            int idCounter = 1;

            // Ana kategoriler (Level 0)
            foreach (var mainCategory in _mainCategories)
            {
                var category = new Category
                {
                    Id = idCounter++,
                    Name = mainCategory,
                    Description = $"{mainCategory} kategorisi için geniş ürün yelpazesi",
                    ImageUrl = _categoryIcons.ContainsKey(mainCategory) ? _categoryIcons[mainCategory] : "📦",
                    ParentCategoryId = null,
                    Level = 0,
                    ProductCount = _random.Next(50, 500)
                };
                categories.Add(category);

                // Alt kategoriler (Level 1)
                if (_subCategories.ContainsKey(mainCategory))
                {
                    var subCats = _subCategories[mainCategory];
                    var selectedSubCats = subCats.OrderBy(x => _random.Next()).Take(_random.Next(3, subCats.Length + 1)).ToList();

                    foreach (var subCat in selectedSubCats)
                    {
                        // Alt kategori için icon belirle
                        var subCategoryIcon = GetCategoryIcon(subCat);
                        
                        var subCategory = new Category
                        {
                            Id = idCounter++,
                            Name = subCat,
                            Description = $"{mainCategory} - {subCat} kategorisi",
                            ImageUrl = subCategoryIcon,
                            ParentCategoryId = category.Id,
                            Level = 1,
                            ProductCount = _random.Next(10, 150)
                        };
                        categories.Add(subCategory);

                        // Üçüncü seviye kategoriler (Level 2)
                        if (_thirdLevelCategories.ContainsKey(subCat))
                        {
                            var thirdLevelCats = _thirdLevelCategories[subCat];
                            var selectedThirdLevel = thirdLevelCats.OrderBy(x => _random.Next()).Take(_random.Next(2, Math.Min(5, thirdLevelCats.Length) + 1)).ToList();

                            foreach (var thirdCat in selectedThirdLevel)
                            {
                                var thirdCategoryIcon = GetCategoryIcon(thirdCat);
                                
                                var thirdCategory = new Category
                                {
                                    Id = idCounter++,
                                    Name = thirdCat,
                                    Description = $"{mainCategory} - {subCat} - {thirdCat}",
                                    ImageUrl = thirdCategoryIcon,
                                    ParentCategoryId = subCategory.Id,
                                    Level = 2,
                                    ProductCount = _random.Next(5, 80)
                                };
                                categories.Add(thirdCategory);
                            }
                        }
                    }
                }
            }

            // İç içe yapıyı oluştur
            BuildCategoryTree(categories);

            _logger.LogInformation("{Count} kategori oluşturuldu", categories.Count);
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

        private string GetCategoryIcon(string categoryName)
        {
            // Ana kategori iconları
            if (_categoryIcons.ContainsKey(categoryName))
                return _categoryIcons[categoryName];

            // Alt kategori iconları için mapping (tekrarları kaldırdık)
            var iconMap = new Dictionary<string, string>
            {
                // Emlak alt kategorileri
                { "Konut", "🏘️" }, { "İş Yeri", "🏢" }, { "Arsa", "🌾" }, { "Turizm İşletme", "🏨" },
                { "Devre Mülk", "🏖️" }, { "Bina", "🏗️" }, { "Projeler", "📐" },
                
                // Vasıta alt kategorileri
                { "Otomobil", "🚙" }, { "Motosiklet", "🏍️" }, { "Kamyon", "🚚" }, { "Minibüs", "🚐" },
                { "Otobüs", "🚌" }, { "Kamyonet", "🚛" }, { "Traktör", "🚜" }, { "Diğer", "🚗" },
                
                // Yedek Parça
                { "Otomotiv Yedek Parça", "🔩" }, { "Aksesuar", "💎" }, { "Donanım", "⚙️" },
                { "Lastik & Jant", "⭕" }, { "Motor & Şanzıman", "🔧" }, { "Elektrik & Elektronik", "⚡" },
                
                // İkinci El
                { "Elektronik", "📱" }, { "Bilgisayar", "💻" }, { "Telefon", "📞" }, { "Tablet", "📱" },
                { "Fotoğraf & Kamera", "📷" }, { "Ev & Yaşam", "🏡" }, { "Giyim & Aksesuar", "👔" },
                
                // İş Makineleri
                { "İş Makineleri", "🏗️" }, { "Tarım Makineleri", "🚜" }, { "Sanayi", "🏭" },
                { "Elektrik & Enerji", "⚡" }, { "İnşaat & Yapı", "🏗️" }, { "İmalat & Endüstri", "⚙️" },
                
                // Ustalar
                { "Tadilat & Dekorasyon", "🛠️" }, { "Temizlik", "🧹" }, { "Nakliyat", "🚚" },
                { "Elektrik & Tesisat", "⚡" }, { "Boyama & Badana", "🎨" }, { "Tesisat & Su Tesisatı", "🚿" },
                
                // Özel Ders
                { "Matematik", "➕" }, { "Fizik", "⚛️" }, { "Kimya", "🧪" }, { "İngilizce", "🇬🇧" },
                { "Müzik", "🎵" }, { "Resim", "🎨" }, { "Spor", "⚽" }, { "Yazılım", "💻" },
                
                // İş İlanları
                { "İnsan Kaynakları", "👥" }, { "Satış & Pazarlama", "📊" }, { "Muhasebe & Finans", "💰" },
                { "Bilişim & Teknoloji", "💻" }, { "Eğitim", "📚" }, { "Sağlık", "🏥" }, { "Mühendislik", "🔧" },
                
                // Hayvanlar
                { "Köpek", "🐕" }, { "Kedi", "🐱" }, { "Kuş", "🐦" }, { "Balık", "🐠" },
                { "Tavşan", "🐰" }, { "Hamster", "🐹" }, { "Diğer Evcil Hayvanlar", "🐾" }, { "Hayvan Aksesuarları", "🦴" },
                
                // Ev ve Bahçe
                { "Mobilya", "🪑" }, { "Dekorasyon", "🖼️" }, { "Bahçe", "🌳" }, { "Mutfak Gereçleri", "🍳" },
                { "Banyo", "🛁" }, { "Aydınlatma", "💡" }, { "Halı & Kilim", "🧶" },
                
                // Üçüncü seviye kategoriler
                { "Satılık Daire", "🏠" }, { "Kiralık Daire", "🔑" }, { "Satılık Villa", "🏰" },
                { "Kiralık Villa", "🏡" }, { "Satılık Müstakil", "🏘️" }, { "Kiralık Müstakil", "🏚️" },
                { "Binek Araç", "🚗" }, { "Ticari Araç", "🚐" }, { "SUV", "🚙" }, { "Hatchback", "🚗" },
                { "Sedan", "🚙" }, { "Station Wagon", "🚐" }, { "Coupe", "🏎️" }, { "Cabrio", "🚗" },
                { "Laptop", "💻" }, { "Masaüstü Bilgisayar", "🖥️" }, { "Monitör", "🖥️" }, { "Yazıcı", "🖨️" },
                { "Klavye & Mouse", "⌨️" }, { "Kulaklık", "🎧" }, { "Hoparlör", "🔊" },
                { "iPhone", "📱" }, { "Samsung", "📱" }, { "Xiaomi", "📱" }, { "Huawei", "📱" },
                { "Oppo", "📱" }, { "Diğer Markalar", "📱" },
                { "Boyama", "🎨" }, { "Döşeme", "🛋️" }, { "Tadilat", "🔨" },
                { "Mobilya Montajı", "🪑" }, { "Duvar Kağıdı", "🖼️" },
                { "İlkokul", "📚" }, { "Ortaokul", "📖" }, { "Lise", "📘" }, { "Üniversite", "🎓" },
                { "YKS Hazırlık", "📝" }, { "KPSS", "📋" }, { "ALES", "📊" },
                { "Golden Retriever", "🐕" }, { "Labrador", "🐕" }, { "Alman Kurdu", "🐕" },
                { "Bulldog", "🐕" }, { "Poodle", "🐕" }, { "Chihuahua", "🐕" }, { "Diğer Irklar", "🐾" },
                { "Webcam", "📹" },
                
                // Yedek Parça alt kategorileri
                { "Otomotiv", "🚗" }, { "Beyaz Eşya", "❄️" },
                
                // TV & Ses Sistemleri
                { "TV & Ses Sistemleri", "📺" }, { "Oyun Konsolları", "🎮" }
            };

            return iconMap.ContainsKey(categoryName) ? iconMap[categoryName] : "📦";
        }
    }
}

