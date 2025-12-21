using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Restaurant.Common;
using Restaurant.Infrastructure;
using Restaurant.Infrastructure.Models;
using System.IO;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Додавання контролерів та Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Restaurant API", Version = "v1" });

    // Налаштування Swagger для JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Налаштування підключення до бази даних SQLite
// Файл бази даних буде створений в кореневій папці проекту Restaurant.REST
string dbPath = Path.Combine(builder.Environment.ContentRootPath, "Restaurant.db");

builder.Services.AddDbContext<RestaurantContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Налаштування Identity
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    // Налаштування пароля
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // Налаштування користувача
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<RestaurantContext>()
.AddDefaultTokenProviders();

// Налаштування JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "RestaurantSecretKey2025!DeliciousFoodAndGreatService";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "RestaurantAPI",
        ValidAudience = jwtSettings["Audience"] ?? "RestaurantAPIUsers",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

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

// Налаштування HTTP конвеєра
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ВАЖЛИВО: UseAuthentication повинен бути ПЕРЕД UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Ініціалізація ролей (виконується при старті додатку)
await InitializeRoles(app.Services);

// Ініціалізація адміністратора
await InitializeAdmin(app.Services);

// Ініціалізація тестових даних
await InitializeTestData(app.Services);

app.Run();

// Метод для ініціалізації ролей
static async Task InitializeRoles(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Manager", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// Метод для ініціалізації адміністратора
static async Task InitializeAdmin(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    // Дані адміністратора за замовчуванням
    const string adminEmail = "admin@restaurant.com";
    const string adminPassword = "Admin123!";

    // Перевіряємо, чи адміністратор вже існує
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser != null)
    {
        return; // Адміністратор вже існує
    }

    // Створюємо нового адміністратора
    adminUser = new User
    {
        UserName = adminEmail,
        Email = adminEmail,
        EmailConfirmed = true
    };

    var result = await userManager.CreateAsync(adminUser, adminPassword);
    if (result.Succeeded)
    {
        // Призначаємо роль Admin
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}

// Метод для ініціалізації тестових даних
static async Task InitializeTestData(IServiceProvider serviceProvider)
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<RestaurantContext>();

    // Перевіряємо, чи вже є дані в базі
    if (await context.MenuItems.AnyAsync())
    {
        return; // Дані вже існують, не додаємо повторно
    }

    // Створюємо тестові страви
    var dish1MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Борщ український",
        Price = 120.00m,
        Description = "Традиційний український борщ зі сметаною",
        Discriminator = "Dish"
    };

    var dish1 = new DishModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dish1MenuItem.Id,
        MenuItem = dish1MenuItem,
        Calories = 250,
        CuisineType = "Українська",
        IsVegetarian = false
    };

    var dish2MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Вареники з картоплею",
        Price = 95.00m,
        Description = "Домашні вареники з картоплею та цибулею",
        Discriminator = "Dish"
    };

    var dish2 = new DishModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dish2MenuItem.Id,
        MenuItem = dish2MenuItem,
        Calories = 320,
        CuisineType = "Українська",
        IsVegetarian = true
    };

    var dish3MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Котлета по-київськи",
        Price = 180.00m,
        Description = "Класична котлета по-київськи з маслом",
        Discriminator = "Dish"
    };

    var dish3 = new DishModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dish3MenuItem.Id,
        MenuItem = dish3MenuItem,
        Calories = 450,
        CuisineType = "Українська",
        IsVegetarian = false
    };

    // Створюємо тестові напої
    var beverage1MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Квас",
        Price = 35.00m,
        Description = "Домашній хлібний квас",
        Discriminator = "Beverage"
    };

    var beverage1 = new BeverageModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = beverage1MenuItem.Id,
        MenuItem = beverage1MenuItem,
        Volume = 500,
        IsAlcoholic = false,
        Temperature = "Холодний"
    };

    var beverage2MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Узвар",
        Price = 40.00m,
        Description = "Традиційний узвар з сушених фруктів",
        Discriminator = "Beverage"
    };

    var beverage2 = new BeverageModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = beverage2MenuItem.Id,
        MenuItem = beverage2MenuItem,
        Volume = 300,
        IsAlcoholic = false,
        Temperature = "Гарячий"
    };

    var beverage3MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Пиво",
        Price = 55.00m,
        Description = "Світле пиво",
        Discriminator = "Beverage"
    };

    var beverage3 = new BeverageModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = beverage3MenuItem.Id,
        MenuItem = beverage3MenuItem,
        Volume = 500,
        IsAlcoholic = true,
        Temperature = "Холодний"
    };

    // Створюємо тестові десерти
    var dessert1MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Медовик",
        Price = 85.00m,
        Description = "Традиційний торт медовик",
        Discriminator = "Dessert"
    };

    var dessert1 = new DessertModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dessert1MenuItem.Id,
        MenuItem = dessert1MenuItem,
        SugarContent = 45,
        Type = "Торт",
        IsGlutenFree = false
    };

    var dessert2MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Сирники",
        Price = 75.00m,
        Description = "Сирники зі сметаною та варенням",
        Discriminator = "Dessert"
    };

    var dessert2 = new DessertModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dessert2MenuItem.Id,
        MenuItem = dessert2MenuItem,
        SugarContent = 30,
        Type = "Сирники",
        IsGlutenFree = false
    };

    var dessert3MenuItem = new MenuItemModel
    {
        Id = Guid.NewGuid(),
        Name = "Шоколадний торт",
        Price = 95.00m,
        Description = "Шоколадний торт з кремом",
        Discriminator = "Dessert"
    };

    var dessert3 = new DessertModel
    {
        Id = Guid.NewGuid(),
        MenuItemId = dessert3MenuItem.Id,
        MenuItem = dessert3MenuItem,
        SugarContent = 60,
        Type = "Торт",
        IsGlutenFree = false
    };

    // Додаємо дані в контекст
    await context.MenuItems.AddRangeAsync(
        dish1MenuItem, dish2MenuItem, dish3MenuItem,
        beverage1MenuItem, beverage2MenuItem, beverage3MenuItem,
        dessert1MenuItem, dessert2MenuItem, dessert3MenuItem
    );

    await context.Dishes.AddRangeAsync(dish1, dish2, dish3);
    await context.Beverages.AddRangeAsync(beverage1, beverage2, beverage3);
    await context.Desserts.AddRangeAsync(dessert1, dessert2, dessert3);

    // Зберігаємо зміни
    await context.SaveChangesAsync();
}
