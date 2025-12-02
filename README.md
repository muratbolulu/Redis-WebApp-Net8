# Redis Web Application

ASP.NET Core MVC tabanlı, Redis cache entegrasyonlu kategori yönetim web uygulaması.

## 📋 Proje Hakkında

Bu proje, Redis cache kullanarak performanslı kategori yönetimi yapan bir web uygulamasıdır. Sahibinden.com tarzı hiyerarşik kategori yapısını destekler ve 3 seviyeli iç içe kategori yapısına sahiptir.

## 🚀 Özellikler

- **Hiyerarşik Kategori Yapısı**: 3 seviyeli iç içe kategori sistemi
- **Redis Cache Entegrasyonu**: StackExchange.Redis ile performanslı cache yönetimi
- **Rastgele Kategori Üretimi**: Dinamik kategori oluşturma sistemi
- **Emoji İkonlar**: 100+ kategori için görsel ikon desteği
- **Responsive Tasarım**: Bootstrap 5 ile modern ve uyumlu arayüz
- **Hata Toleransı**: Redis bağlantısı olmasa bile uygulama çalışmaya devam eder
- **Cache Yönetimi**: Cache temizleme ve yenileme özellikleri

## 🛠️ Teknolojiler

- **.NET 8.0**
- **ASP.NET Core MVC**
- **StackExchange.Redis** (2.7.33)
- **Bootstrap 5**
- **jQuery**

## 📁 Proje Yapısı

```
WebMvc/
├── Controllers/
│   ├── CategoryController.cs    # Kategori işlemleri
│   └── HomeController.cs        # Ana sayfa
├── Models/
│   ├── Category.cs              # Kategori modeli
│   └── ErrorViewModel.cs        # Hata modeli
├── Services/
│   ├── Abstract/
│   │   ├── ICategoryService.cs
│   │   └── ICategoryCacheService.cs
│   └── Concrete/
│       ├── CategoryService.cs      # Kategori servisi
│       └── CategoryCacheService.cs # Redis cache servisi
├── Views/
│   ├── Category/                 # Kategori görünümleri
│   ├── Home/                     # Ana sayfa görünümleri
│   └── Shared/                   # Paylaşılan görünümler
├── wwwroot/                      # Statik dosyalar
├── Program.cs                    # Uygulama yapılandırması
└── appsettings.json             # Yapılandırma dosyası
```

## ⚙️ Kurulum

### Gereksinimler

- .NET 8.0 SDK
- Redis Server (opsiyonel - cache olmadan da çalışır)

### Adımlar

1. **Projeyi klonlayın veya indirin**

2. **Redis bağlantı ayarlarını yapılandırın**

   `appsettings.json` veya `appsettings.Development.json` dosyasını açın ve Redis connection string'i ekleyin:

   ```json
   {
     "Redis": {
       "ConnectionString": "localhost:6379"
     }
   }
   ```

   **Not**: Redis bağlantı string'i boş bırakılırsa, uygulama cache olmadan çalışmaya devam eder.

3. **Bağımlılıkları yükleyin**

   ```bash
   cd WebMvc
   dotnet restore
   ```

4. **Uygulamayı çalıştırın**

   ```bash
   dotnet run
   ```

5. **Tarayıcıda açın**

   Uygulama genellikle şu adreste çalışır:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`

   Port numarası `Properties/launchSettings.json` dosyasında tanımlıdır.

## 📖 Kullanım

### Ana Sayfa

Ana sayfada tüm ana kategoriler listelenir. Sol tarafta accordion menü ile kategoriler arasında gezinebilirsiniz.

### Kategori Listesi

- `/Category` veya `/Category/Index` - Tüm ana kategorileri listeler
- Her kategori için alt kategoriler ve ürün sayısı gösterilir

### Kategori Detayları

- `/Category/Details/{id}` - Belirli bir kategorinin detaylarını gösterir
- Alt kategoriler ve hiyerarşik yapı görüntülenir

### Cache Yönetimi

- Cache otomatik olarak yönetilir
- İlk yüklemede kategoriler oluşturulur ve Redis'e kaydedilir
- Cache süresi: 1 saat (varsayılan)
- Cache yenileme için `RefreshCache` endpoint'i kullanılabilir

## 🔧 Yapılandırma

### Redis Bağlantı Parametreleri

Uygulama otomatik olarak aşağıdaki parametreleri ekler:

- `connectTimeout`: 10000ms
- `syncTimeout`: 10000ms
- `asyncTimeout`: 10000ms
- `abortConnect`: false
- `connectRetry`: 3
- `reconnectRetryPolicy`: ExponentialRetry (1000ms - 10000ms)

### Cache Ayarları

- **Cache Key**: `categories_all`
- **Varsayılan TTL**: 1 saat
- **Serialization**: JSON (System.Text.Json)

## 📦 Bağımlılıklar

```xml
<PackageReference Include="StackExchange.Redis" Version="2.7.33" />
```

## 🐛 Sorun Giderme

### Redis Bağlantı Hatası

Eğer Redis sunucusuna bağlanılamazsa:

1. Redis sunucusunun çalıştığından emin olun
2. Connection string'in doğru olduğunu kontrol edin
3. Firewall ayarlarını kontrol edin
4. Uygulama cache olmadan çalışmaya devam edecektir

### Port Çakışması

Eğer port zaten kullanılıyorsa:

1. `Properties/launchSettings.json` dosyasını açın
2. Port numaralarını değiştirin
3. Uygulamayı yeniden başlatın

## 📝 Notlar

- Redis bağlantısı olmasa bile uygulama çalışmaya devam eder
- Kategoriler her seferinde rastgele oluşturulur
- Cache temizlendiğinde yeni kategoriler oluşturulur
- JSON serialization sırasında circular reference'lar otomatik olarak yönetilir

## 👨‍💻 Geliştirici

Bu proje Redis cache entegrasyonu ve ASP.NET Core MVC öğrenme amaçlı geliştirilmiştir.

## 📄 Lisans

Bu proje eğitim amaçlıdır.
