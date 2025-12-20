using Microsoft.EntityFrameworkCore;
using Restaurant.Common;
using Restaurant.Infrastructure;
using Restaurant.Infrastructure.Models;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Додавання сервісів у контейнер
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Налаштування підключення до бази даних SQLite
string dbPath = Path.Combine(builder.Environment.ContentRootPath, "Restaurant.db");

builder.Services.AddDbContext<RestaurantContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Реєстрація репозиторіїв
builder.Services.AddScoped<IRepository<MenuItemModel>, Repository<MenuItemModel>>();
builder.Services.AddScoped<IRepository<DishModel>, Repository<DishModel>>();
builder.Services.AddScoped<IRepository<BeverageModel>, Repository<BeverageModel>>();
builder.Services.AddScoped<IRepository<DessertModel>, Repository<DessertModel>>();

// Реєстрація CRUD сервісів
builder.Services.AddScoped<ICrudServiceAsyncModel<MenuItemModel>, CrudServiceAsyncModel<MenuItemModel>>();
builder.Services.AddScoped<ICrudServiceAsyncModel<DishModel>, CrudServiceAsyncModel<DishModel>>();
builder.Services.AddScoped<ICrudServiceAsyncModel<BeverageModel>, CrudServiceAsyncModel<BeverageModel>>();
builder.Services.AddScoped<ICrudServiceAsyncModel<DessertModel>, CrudServiceAsyncModel<DessertModel>>();

var app = builder.Build();

// Налаштування конвеєра HTTP запитів
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();