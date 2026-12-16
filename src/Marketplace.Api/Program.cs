using Marketplace.Api.Data;
using Marketplace.Api.Integrations;
using Marketplace.Api.Jobs;
using Marketplace.Api.Repositories;
using Marketplace.Api.Services;
using Marketplace.Api.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddMemoryCache();
builder.Services.AddOutputCache();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Marketplace")));

builder.Services.AddHttpClient<IExchangeRateProvider, ExchangeRateApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ExchangeRates:BaseUrl"]!));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IListingRepository, ListingRepository>();
builder.Services.AddScoped<IListingImageRepository, ListingImageRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IListingService, ListingService>();
builder.Services.AddScoped<IListingImageService, ListingImageService>();
builder.Services.AddScoped<ICurrencyConverter, CachedCurrencyConverter>();
builder.Services.AddScoped<IListingPriceService, ListingPriceService>();
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
builder.Services.AddHostedService<ListingArchiveWorker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseOutputCache();
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
