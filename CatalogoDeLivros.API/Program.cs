using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CatalogoDeLivros.Domain.Interfaces;
using CatalogoDeLivros.Application.Services;
using CatalogoDeLivros.Infrastructure.Data;
using CatalogoDeLivros.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Distributed cache: prefer Redis when configured, otherwise use in-memory for local development
var redisConn = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrWhiteSpace(redisConn))
{
    builder.Services.AddStackExchangeRedisCache(opt => {
        opt.Configuration = redisConn;
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

// Blob service configuration
// Register BlobServiceClient from configuration and register BlobService that receives it via DI
var blobCs = builder.Configuration.GetConnectionString("AzureBlob");
if (string.IsNullOrWhiteSpace(blobCs))
{
    // In development, register an in-memory blob service to avoid needing Azurite
    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddSingleton<CatalogoDeLivros.Infrastructure.Services.IBlobService, CatalogoDeLivros.Infrastructure.Services.InMemoryBlobService>();
    }
    else
    {
        // Fail fast to make missing configuration obvious in non-development environments
        throw new InvalidOperationException("Missing 'AzureBlob' connection string. Set ConnectionStrings:AzureBlob or run Azurite locally.");
    }
}
else
{
    builder.Services.AddSingleton(new Azure.Storage.Blobs.BlobServiceClient(blobCs));
    builder.Services.AddSingleton<CatalogoDeLivros.Infrastructure.Services.IBlobService, CatalogoDeLivros.Infrastructure.Services.BlobService>();
}

// DbContext
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(conn, sqlOptions => sqlOptions.EnableRetryOnFailure())
);

// DI
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<BookService>();
// register operation services
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookSelectService, CatalogoDeLivros.Application.Services.BookSelectService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookInsertService, CatalogoDeLivros.Application.Services.BookInsertService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookUpdateService, CatalogoDeLivros.Application.Services.BookUpdateService>();
builder.Services.AddScoped<CatalogoDeLivros.Application.Services.IBookDeleteService, CatalogoDeLivros.Application.Services.BookDeleteService>();

var app = builder.Build();

// Ensure target database exists and apply migrations. Create the database from master if it doesn't exist
try
{
    var cs = builder.Configuration.GetConnectionString("DefaultConnection");
    var builderCsb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(cs);
    var targetDb = builderCsb.InitialCatalog;
    if (string.IsNullOrWhiteSpace(targetDb)) targetDb = "CatalogoDeLivrosDb";

    // connect to master to create target database if needed
    var masterCsb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(cs) { InitialCatalog = "master" };
    var masterConnStr = masterCsb.ConnectionString;

    var created = false;
    var attempts = 0;
    while (!created && attempts < 20)
    {
        attempts++;
        try
        {
            using var sql = new Microsoft.Data.SqlClient.SqlConnection(masterConnStr);
            sql.Open();
            using var cmd = sql.CreateCommand();
            cmd.CommandText = $"IF DB_ID(N'{targetDb}') IS NULL CREATE DATABASE [{targetDb}];";
            cmd.ExecuteNonQuery();
            created = true;
        }
        catch (Exception ex)
        {
            Log.Logger?.Warning(ex, "Could not create or connect to master DB yet (attempt {Attempt}). Retrying...", attempts);
            System.Threading.Thread.Sleep(2000);
        }
    }

    if (!created)
    {
        Log.Logger?.Error("Failed to ensure database {Db} exists after multiple attempts.", targetDb);
    }

    // now run EF migrations against the configured context
    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }
        catch (Exception ex)
        {
            Log.Logger?.Error(ex, "An error occurred while migrating or initializing the database.");
        }
    }
}
catch (Exception ex)
{
    Log.Logger?.Error(ex, "Unexpected error when ensuring database exists.");
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
