using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Rate Limiting konfigürasyonu
builder.Services.AddRateLimiter(options =>
{
    // Genel ayarlar
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    
    // Fixed Window Limiter - Sabit pencere bazlı sınırlama
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 10;                    // Pencere başına maksimum 10 istek
        opt.Window = TimeSpan.FromMinutes(1);    // 1 dakikalık pencere
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;                      // Kuyrukta bekleyebilecek maksimum istek
    });

    // Sliding Window Limiter - Kayan pencere bazlı sınırlama
    options.AddSlidingWindowLimiter("sliding", opt =>
    {
        opt.PermitLimit = 20;                    // Pencere başına maksimum 20 istek
        opt.Window = TimeSpan.FromMinutes(1);    // 1 dakikalık pencere
        opt.SegmentsPerWindow = 4;               // Pencereyi 4 segmente böl
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 5;
    });

    // Token Bucket Limiter - Token bazlı sınırlama (burst trafiğe izin verir)
    options.AddTokenBucketLimiter("token", opt =>
    {
        opt.TokenLimit = 100;                    // Maksimum token sayısı
        opt.TokensPerPeriod = 10;                // Her periyotta eklenen token
        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(10); // Token yenileme periyodu
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 5;
    });

    // Concurrency Limiter - Eşzamanlı istek sınırlama
    options.AddConcurrencyLimiter("concurrent", opt =>
    {
        opt.PermitLimit = 5;                     // Maksimum 5 eşzamanlı istek
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 10;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Rate Limiting middleware'i Authorization'dan ÖNCE ekle
app.UseRateLimiter();

app.UseAuthorization();

// Tüm controller'lara "fixed" policy uygula
app.MapControllers().RequireRateLimiting("fixed");

app.Run();
