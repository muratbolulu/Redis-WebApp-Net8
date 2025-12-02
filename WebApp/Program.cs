using WebApp.Services.Abstract;
using WebApp.Services.Concrete;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

#region Redis Local Cache Configuration
var redisConnectionString = builder.Configuration.GetSection("Redis:ConnectionString").Value;

if (!string.IsNullOrWhiteSpace(redisConnectionString))
{
    // Connection string'e timeout ve retry parametreleri ekle
    var connectionStringBuilder = new System.Text.StringBuilder(redisConnectionString);
    
    // Eğer zaten parametreler yoksa ekle
    if (!redisConnectionString.Contains("connectTimeout"))
    {
        connectionStringBuilder.Append(",connectTimeout=10000");
    }
    if (!redisConnectionString.Contains("syncTimeout"))
    {
        connectionStringBuilder.Append(",syncTimeout=10000");
    }
    if (!redisConnectionString.Contains("asyncTimeout"))
    {
        connectionStringBuilder.Append(",asyncTimeout=10000");
    }
    if (!redisConnectionString.Contains("abortConnect"))
    {
        connectionStringBuilder.Append(",abortConnect=false");
    }
    if (!redisConnectionString.Contains("connectRetry"))
    {
        connectionStringBuilder.Append(",connectRetry=3");
    }

    var enhancedConnectionString = connectionStringBuilder.ToString();

    // Redis Connection Multiplexer
    builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    {
        try
        {
            var configurationOptions = ConfigurationOptions.Parse(enhancedConnectionString);
            configurationOptions.ConnectTimeout = 10000;
            configurationOptions.SyncTimeout = 10000;
            configurationOptions.AsyncTimeout = 10000;
            configurationOptions.AbortOnConnectFail = false;
            configurationOptions.ConnectRetry = 3;
            configurationOptions.ReconnectRetryPolicy = new ExponentialRetry(1000, 10000);
            
            var logger = sp.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("Redis bağlantısı kuruluyor...");
            
            var multiplexer = ConnectionMultiplexer.Connect(configurationOptions);
            
            multiplexer.ConnectionFailed += (sender, e) =>
            {
                logger.LogWarning("Redis bağlantı hatası: {Exception}", e.Exception?.Message);
            };
            
            multiplexer.ConnectionRestored += (sender, e) =>
            {
                logger.LogInformation("Redis bağlantısı yeniden kuruldu");
            };
            
            logger.LogInformation("Redis bağlantısı başarıyla kuruldu");
            return multiplexer;
        }
        catch (Exception ex)
        {
            var logger = sp.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Redis bağlantısı kurulamadı. Uygulama cache olmadan devam edecek.");
            // Bağlantı kurulamazsa null döndür, uygulama cache olmadan çalışabilmeli
            return null!;
        }
    });

    // Redis Database (local cache için)
    builder.Services.AddSingleton<IDatabase>(sp =>
    {
        try
        {
            var multiplexer = sp.GetRequiredService<IConnectionMultiplexer>();
            if (multiplexer == null || !multiplexer.IsConnected)
            {
                var logger = sp.GetRequiredService<ILogger<Program>>();
                logger.LogWarning("Redis multiplexer mevcut değil veya bağlı değil");
                return null!;
            }
            return multiplexer.GetDatabase();
        }
        catch (Exception ex)
        {
            var logger = sp.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Redis database oluşturulamadı");
            return null!;
        }
    });
}
#endregion

#region Application Services
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryCacheService, CategoryCacheService>();
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
