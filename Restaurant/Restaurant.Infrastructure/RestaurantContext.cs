using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurant.Infrastructure.Models;


namespace Restaurant.Infrastructure
{
    public class RestaurantContext : IdentityDbContext<User>
    {
        // DbSet для кожної таблиці
        public DbSet<MenuItemModel> MenuItems { get; set; }
        public DbSet<DishModel> Dishes { get; set; }
        public DbSet<BeverageModel> Beverages { get; set; }
        public DbSet<DessertModel> Desserts { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<OrderItemModel> OrderItems { get; set; }

        // Конструктор з параметрами для налаштування підключення
        public RestaurantContext(DbContextOptions<RestaurantContext> options)
            : base(options)
        {
        }

        // Конструктор без параметрів (для міграцій)
        public RestaurantContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Шлях до файлу бази даних SQLite
                // Для міграцій використовується цей шлях
                string dbPath = "Restaurant.db";
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Конфігурація MenuItemModel
            modelBuilder.Entity<MenuItemModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.Description)
                    .HasMaxLength(1000);
                entity.Property(e => e.Discriminator)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            // Конфігурація DishModel (один-до-одного з MenuItemModel)
            modelBuilder.Entity<DishModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MenuItemId)
                    .IsRequired();
                entity.Property(e => e.CuisineType)
                    .HasMaxLength(100);

                entity.HasOne(d => d.MenuItem)
                    .WithMany()
                    .HasForeignKey(d => d.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфігурація BeverageModel (один-до-одного з MenuItemModel)
            modelBuilder.Entity<BeverageModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MenuItemId)
                    .IsRequired();
                entity.Property(e => e.Temperature)
                    .HasMaxLength(50);

                entity.HasOne(b => b.MenuItem)
                    .WithMany()
                    .HasForeignKey(b => b.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфігурація DessertModel (один-до-одного з MenuItemModel)
            modelBuilder.Entity<DessertModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MenuItemId)
                    .IsRequired();
                entity.Property(e => e.Type)
                    .HasMaxLength(100);

                entity.HasOne(d => d.MenuItem)
                    .WithMany()
                    .HasForeignKey(d => d.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфігурація OrderModel
            modelBuilder.Entity<OrderModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderDate)
                    .IsRequired();
                entity.Property(e => e.TotalAmount)
                    .HasColumnType("decimal(18,2)");
                entity.Property(e => e.CustomerName)
                    .HasMaxLength(200);

                // Зв'язок один-до-багатьох з OrderItemModel
                entity.HasMany(o => o.OrderItems)
                    .WithOne(oi => oi.Order)
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Конфігурація OrderItemModel
            modelBuilder.Entity<OrderItemModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderId)
                    .IsRequired();
                entity.Property(e => e.MenuItemId)
                    .IsRequired();
                entity.Property(e => e.Quantity)
                    .IsRequired();
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(18,2)");

                // Зв'язок з MenuItemModel
                entity.HasOne(oi => oi.MenuItem)
                    .WithMany()
                    .HasForeignKey(oi => oi.MenuItemId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}