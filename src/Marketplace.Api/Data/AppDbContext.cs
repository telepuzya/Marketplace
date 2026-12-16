using Marketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Listing> Listings => Set<Listing>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<ListingImage> ListingImages => Set<ListingImage>();

    private const string SeedPasswordHash = "100000.AAECAwQFBgcICQoLDA0ODw==.OXIGQ0kq5id2vO+plZcThyZ2Mseaskr6zrwDi5cqTTA=";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.DisplayName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);
            entity.Property(user => user.PasswordHash).HasMaxLength(256).IsRequired();

            entity.HasData(
                new User
                {
                    Id = 1,
                    Email = "admin@example.com",
                    DisplayName = "Адміністратор",
                    Role = UserRole.Admin,
                    PasswordHash = SeedPasswordHash,
                    CreatedAt = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    Email = "seller@example.com",
                    DisplayName = "Олена Продавець",
                    Role = UserRole.Seller,
                    PasswordHash = SeedPasswordHash,
                    CreatedAt = new DateTime(2026, 1, 10, 9, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 3,
                    Email = "buyer@example.com",
                    DisplayName = "Ігор Покупець",
                    Role = UserRole.Buyer,
                    PasswordHash = SeedPasswordHash,
                    CreatedAt = new DateTime(2026, 2, 15, 9, 0, 0, DateTimeKind.Utc)
                });
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(60).IsRequired();
            entity.Property(category => category.Slug).HasMaxLength(60).IsRequired();
            entity.HasIndex(category => category.Slug).IsUnique();

            entity.HasData(
                new Category { Id = 1, Name = "Електроніка", Slug = "electronics" },
                new Category { Id = 2, Name = "Одяг", Slug = "clothing" },
                new Category { Id = 3, Name = "Дім", Slug = "home" },
                new Category { Id = 4, Name = "Книги", Slug = "books" },
                new Category { Id = 5, Name = "Спорт", Slug = "sports" });
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.HasKey(listing => listing.Id);
            entity.Property(listing => listing.Title).HasMaxLength(150).IsRequired();
            entity.Property(listing => listing.Description).HasMaxLength(2000).IsRequired();
            entity.Property(listing => listing.Price).HasPrecision(18, 2);
            entity.Property(listing => listing.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(listing => new { listing.Status, listing.CategoryId });

            entity.HasOne(listing => listing.Seller)
                .WithMany(user => user.Listings)
                .HasForeignKey(listing => listing.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(listing => listing.Category)
                .WithMany(category => category.Listings)
                .HasForeignKey(listing => listing.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Listing
                {
                    Id = 1,
                    Title = "Навушники Sony WH-1000XM4",
                    Description = "Бездротові навушники з активним шумозаглушенням",
                    Price = 6500m,
                    Status = ListingStatus.Published,
                    CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 1
                },
                new Listing
                {
                    Id = 2,
                    Title = "Гірський велосипед",
                    Description = "Рама 18 дюймів, у хорошому стані",
                    Price = 9800m,
                    Status = ListingStatus.Published,
                    CreatedAt = new DateTime(2026, 3, 5, 12, 0, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 5
                },
                new Listing
                {
                    Id = 3,
                    Title = "Зимова куртка",
                    Description = "Розмір M, водонепроникна мембрана",
                    Price = 2400m,
                    Status = ListingStatus.Published,
                    CreatedAt = new DateTime(2026, 3, 10, 15, 30, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 2
                },
                new Listing
                {
                    Id = 4,
                    Title = "Книга «Чистий код»",
                    Description = "Видання 2019 року",
                    Price = 350m,
                    Status = ListingStatus.Draft,
                    CreatedAt = new DateTime(2026, 3, 12, 9, 0, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 4
                },
                new Listing
                {
                    Id = 5,
                    Title = "Ноутбук Lenovo ThinkPad",
                    Description = "Ryzen 7, 16 ГБ ОЗП, SSD 512 ГБ",
                    Price = 25000m,
                    Status = ListingStatus.Sold,
                    CreatedAt = new DateTime(2026, 3, 14, 11, 0, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 1
                },
                new Listing
                {
                    Id = 6,
                    Title = "Настільна лампа",
                    Description = "LED, регулювання яскравості",
                    Price = 780m,
                    Status = ListingStatus.Published,
                    CreatedAt = new DateTime(2026, 3, 20, 14, 0, 0, DateTimeKind.Utc),
                    SellerId = 2,
                    CategoryId = 3
                });
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(favorite => new { favorite.UserId, favorite.ListingId });

            entity.HasOne(favorite => favorite.User)
                .WithMany(user => user.Favorites)
                .HasForeignKey(favorite => favorite.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(favorite => favorite.Listing)
                .WithMany(listing => listing.Favorites)
                .HasForeignKey(favorite => favorite.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(message => message.Id);
            entity.Property(message => message.Body).HasMaxLength(2000).IsRequired();

            entity.HasOne(message => message.Listing)
                .WithMany(listing => listing.Messages)
                .HasForeignKey(message => message.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(message => message.Sender)
                .WithMany(user => user.SentMessages)
                .HasForeignKey(message => message.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(message => message.Recipient)
                .WithMany(user => user.ReceivedMessages)
                .HasForeignKey(message => message.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ListingImage>(entity =>
        {
            entity.HasKey(image => image.Id);
            entity.Property(image => image.FileName).HasMaxLength(64).IsRequired();
            entity.HasIndex(image => image.FileName).IsUnique();
            entity.Property(image => image.ContentType).HasMaxLength(50).IsRequired();

            entity.HasOne(image => image.Listing)
                .WithMany(listing => listing.Images)
                .HasForeignKey(image => image.ListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
