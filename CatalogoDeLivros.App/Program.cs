using System;
using Serilog;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: Serilog.RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Http client for API calls (used by controllers to fetch books)
builder.Services.AddHttpClient("api", client => {
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5150/");
});

// Database access for fallback when API is not reachable
builder.Services.AddDbContext<CatalogoDeLivros.Infrastructure.Data.AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CatalogoDeLivros.Application.Services.BookService>();
// repository DI
builder.Services.AddScoped<CatalogoDeLivros.Domain.Interfaces.IBookRepository, CatalogoDeLivros.Infrastructure.Repositories.BookRepository>();
// register operation services
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookSelectService, CatalogoDeLivros.Application.Services.BookSelectService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookInsertService, CatalogoDeLivros.Application.Services.BookInsertService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookUpdateService, CatalogoDeLivros.Application.Services.BookUpdateService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookDeleteService, CatalogoDeLivros.Application.Services.BookDeleteService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookUploadService, CatalogoDeLivros.App.Services.BookUploadService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Always use the exception handler to redirect to a friendly error page when unhandled exceptions occur.
app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
