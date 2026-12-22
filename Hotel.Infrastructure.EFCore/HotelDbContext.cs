using Hotel.Domain.Model;
using Hotel.Shared;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.EFCore;

public class HotelDbContext(DbContextOptions<HotelDbContext> options) : DbContext(options)
{
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.ToTable("RoomTypes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.Category).HasConversion<int>();
            entity.Property(x => x.Square).HasPrecision(18, 2);
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.HasOne(x => x.Type).WithMany().HasForeignKey("RoomTypeId").OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Clients");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.Property(x => x.PassportNumber).HasMaxLength(32);
            entity.Property(x => x.LastName).HasMaxLength(100);
            entity.Property(x => x.FirstName).HasMaxLength(100);
            entity.Property(x => x.Patronymic).HasMaxLength(100);
            entity.Property(x => x.Citizenship).HasMaxLength(100);
            entity.HasIndex(x => x.PassportNumber).IsUnique();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).ValueGeneratedOnAdd();
            entity.HasOne(x => x.Client).WithMany().HasForeignKey("ClientId").OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Room).WithMany().HasForeignKey("RoomId").OnDelete(DeleteBehavior.Restrict);
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>().HasData(
            new { Id = 1L, Category = RoomCategory.Economy, Square = 10m, BedNumber = 1L, HasBathroom = false, Price = 1000m },
            new { Id = 2L, Category = RoomCategory.Economy, Square = 12m, BedNumber = 1L, HasBathroom = false, Price = 2000m },
            new { Id = 3L, Category = RoomCategory.Economy, Square = 14m, BedNumber = 1L, HasBathroom = false, Price = 2500m },
            new { Id = 4L, Category = RoomCategory.Standard, Square = 20m, BedNumber = 2L, HasBathroom = false, Price = 4000m },
            new { Id = 5L, Category = RoomCategory.Standard, Square = 22m, BedNumber = 2L, HasBathroom = false, Price = 4500m },
            new { Id = 6L, Category = RoomCategory.Standard, Square = 25m, BedNumber = 2L, HasBathroom = false, Price = 5000m },
            new { Id = 7L, Category = RoomCategory.Deluxe, Square = 30m, BedNumber = 3L, HasBathroom = true, Price = 8000m },
            new { Id = 8L, Category = RoomCategory.Deluxe, Square = 32m, BedNumber = 3L, HasBathroom = true, Price = 8500m },
            new { Id = 9L, Category = RoomCategory.Deluxe, Square = 35m, BedNumber = 3L, HasBathroom = true, Price = 9000m },
            new { Id = 10L, Category = RoomCategory.Suite, Square = 45m, BedNumber = 4L, HasBathroom = true, Price = 15000m },
            new { Id = 11L, Category = RoomCategory.Suite, Square = 48m, BedNumber = 4L, HasBathroom = true, Price = 18000m },
            new { Id = 12L, Category = RoomCategory.Suite, Square = 50m, BedNumber = 4L, HasBathroom = true, Price = 20000m },
            new { Id = 13L, Category = RoomCategory.Presidential, Square = 100m, BedNumber = 5L, HasBathroom = true, Price = 50000m },
            new { Id = 14L, Category = RoomCategory.Presidential, Square = 120m, BedNumber = 5L, HasBathroom = true, Price = 75000m },
            new { Id = 15L, Category = RoomCategory.Presidential, Square = 150m, BedNumber = 5L, HasBathroom = true, Price = 100000m });

        modelBuilder.Entity<Room>().HasData(
            new { Id = 1L, Number = 101L, Floor = 1L, HasBalcony = false, RoomTypeId = 1L },
            new { Id = 2L, Number = 102L, Floor = 1L, HasBalcony = false, RoomTypeId = 2L },
            new { Id = 3L, Number = 103L, Floor = 1L, HasBalcony = false, RoomTypeId = 3L },
            new { Id = 4L, Number = 201L, Floor = 2L, HasBalcony = false, RoomTypeId = 4L },
            new { Id = 5L, Number = 202L, Floor = 2L, HasBalcony = false, RoomTypeId = 5L },
            new { Id = 6L, Number = 203L, Floor = 2L, HasBalcony = false, RoomTypeId = 6L },
            new { Id = 7L, Number = 301L, Floor = 3L, HasBalcony = false, RoomTypeId = 7L },
            new { Id = 8L, Number = 302L, Floor = 3L, HasBalcony = false, RoomTypeId = 8L },
            new { Id = 9L, Number = 303L, Floor = 3L, HasBalcony = false, RoomTypeId = 9L },
            new { Id = 10L, Number = 401L, Floor = 4L, HasBalcony = true, RoomTypeId = 10L },
            new { Id = 11L, Number = 402L, Floor = 4L, HasBalcony = true, RoomTypeId = 11L },
            new { Id = 12L, Number = 403L, Floor = 4L, HasBalcony = true, RoomTypeId = 12L },
            new { Id = 13L, Number = 501L, Floor = 5L, HasBalcony = true, RoomTypeId = 13L },
            new { Id = 14L, Number = 502L, Floor = 5L, HasBalcony = true, RoomTypeId = 14L },
            new { Id = 15L, Number = 503L, Floor = 5L, HasBalcony = true, RoomTypeId = 15L });

        modelBuilder.Entity<Client>().HasData(
            new { Id = 1L, PassportNumber = "1234567890", LastName = "Иванов", FirstName = "Иван", Patronymic = "Иванович", BirthDate = new DateTime(1990, 1, 1), Citizenship = "РФ" },
            new { Id = 2L, PassportNumber = "0987654321", LastName = "Петров", FirstName = "Петр", Patronymic = "Петрович", BirthDate = new DateTime(1985, 5, 15), Citizenship = "РФ" },
            new { Id = 3L, PassportNumber = "1122334455", LastName = "Сидоров", FirstName = "Сидор", Patronymic = "Сидорович", BirthDate = new DateTime(1995, 10, 20), Citizenship = "РФ" },
            new { Id = 4L, PassportNumber = "5544332211", LastName = "Козлов", FirstName = "Константин", Patronymic = "Константинович", BirthDate = new DateTime(1988, 3, 10), Citizenship = "РФ" },
            new { Id = 5L, PassportNumber = "AB123456", LastName = "Smith", FirstName = "John", Patronymic = (string?)null, BirthDate = new DateTime(1992, 7, 25), Citizenship = "USA" },
            new { Id = 6L, PassportNumber = "C01234567", LastName = "Müller", FirstName = "Hans", Patronymic = (string?)null, BirthDate = new DateTime(1980, 12, 5), Citizenship = "Germany" },
            new { Id = 7L, PassportNumber = "PA9876543", LastName = "Dupont", FirstName = "Pierre", Patronymic = (string?)null, BirthDate = new DateTime(1988, 3, 10), Citizenship = "France" },
            new { Id = 8L, PassportNumber = "YA7654321", LastName = "Garcia", FirstName = "Carlos", Patronymic = (string?)null, BirthDate = new DateTime(1992, 7, 25), Citizenship = "Spain" },
            new { Id = 9L, PassportNumber = "N4567890", LastName = "Tanaka", FirstName = "Hiroshi", Patronymic = (string?)null, BirthDate = new DateTime(1980, 12, 5), Citizenship = "Japan" },
            new { Id = 10L, PassportNumber = "K9876543", LastName = "Lee", FirstName = "Michael", Patronymic = (string?)null, BirthDate = new DateTime(1990, 8, 12), Citizenship = "Canada" },
            new { Id = 11L, PassportNumber = "4512789632", LastName = "Новикова", FirstName = "Анна", Patronymic = "Сергеевна", BirthDate = new DateTime(1997, 2, 18), Citizenship = "РФ" },
            new { Id = 12L, PassportNumber = "7812456390", LastName = "Васильев", FirstName = "Дмитрий", Patronymic = "Алексеевич", BirthDate = new DateTime(1987, 9, 3), Citizenship = "РФ" },
            new { Id = 13L, PassportNumber = "PZ453621", LastName = "Bernard", FirstName = "Julie", Patronymic = (string?)null, BirthDate = new DateTime(1994, 4, 22), Citizenship = "France" },
            new { Id = 14L, PassportNumber = "TX893214", LastName = "Brown", FirstName = "Emma", Patronymic = (string?)null, BirthDate = new DateTime(1991, 11, 9), Citizenship = "UK" },
            new { Id = 15L, PassportNumber = "JM6723451", LastName = "Kim", FirstName = "Jisoo", Patronymic = (string?)null, BirthDate = new DateTime(1996, 6, 30), Citizenship = "South Korea" });

        modelBuilder.Entity<Booking>().HasData(
            new { Id = 1L, ArrivalDate = new DateTime(2024, 6, 1), DayNumber = 3L, ClientId = 1L, RoomId = 1L },
            new { Id = 2L, ArrivalDate = new DateTime(2024, 6, 5), DayNumber = 5L, ClientId = 2L, RoomId = 2L },
            new { Id = 3L, ArrivalDate = new DateTime(2024, 6, 10), DayNumber = 2L, ClientId = 3L, RoomId = 6L },
            new { Id = 4L, ArrivalDate = new DateTime(2024, 6, 15), DayNumber = 4L, ClientId = 4L, RoomId = 5L },
            new { Id = 5L, ArrivalDate = new DateTime(2024, 6, 20), DayNumber = 7L, ClientId = 5L, RoomId = 7L },
            new { Id = 6L, ArrivalDate = new DateTime(2024, 6, 25), DayNumber = 3L, ClientId = 6L, RoomId = 8L },
            new { Id = 7L, ArrivalDate = new DateTime(2024, 6, 30), DayNumber = 5L, ClientId = 7L, RoomId = 10L },
            new { Id = 8L, ArrivalDate = new DateTime(2024, 7, 5), DayNumber = 2L, ClientId = 8L, RoomId = 11L },
            new { Id = 9L, ArrivalDate = new DateTime(2024, 7, 10), DayNumber = 4L, ClientId = 9L, RoomId = 13L },
            new { Id = 10L, ArrivalDate = new DateTime(2024, 7, 15), DayNumber = 6L, ClientId = 10L, RoomId = 14L },
            new { Id = 11L, ArrivalDate = new DateTime(2024, 7, 20), DayNumber = 3L, ClientId = 11L, RoomId = 10L },
            new { Id = 12L, ArrivalDate = new DateTime(2024, 7, 25), DayNumber = 4L, ClientId = 12L, RoomId = 10L },
            new { Id = 13L, ArrivalDate = new DateTime(2024, 8, 1), DayNumber = 5L, ClientId = 13L, RoomId = 10L },
            new { Id = 14L, ArrivalDate = new DateTime(2024, 8, 10), DayNumber = 2L, ClientId = 14L, RoomId = 10L },
            new { Id = 15L, ArrivalDate = new DateTime(2024, 7, 22), DayNumber = 3L, ClientId = 15L, RoomId = 11L },
            new { Id = 16L, ArrivalDate = new DateTime(2024, 8, 5), DayNumber = 6L, ClientId = 3L, RoomId = 11L },
            new { Id = 17L, ArrivalDate = new DateTime(2024, 8, 12), DayNumber = 4L, ClientId = 5L, RoomId = 11L },
            new { Id = 18L, ArrivalDate = new DateTime(2024, 8, 15), DayNumber = 7L, ClientId = 6L, RoomId = 13L },
            new { Id = 19L, ArrivalDate = new DateTime(2024, 8, 20), DayNumber = 3L, ClientId = 7L, RoomId = 13L },
            new { Id = 20L, ArrivalDate = new DateTime(2024, 8, 22), DayNumber = 5L, ClientId = 8L, RoomId = 14L },
            new { Id = 21L, ArrivalDate = new DateTime(2024, 8, 25), DayNumber = 4L, ClientId = 9L, RoomId = 14L },
            new { Id = 22L, ArrivalDate = new DateTime(2024, 9, 1), DayNumber = 2L, ClientId = 10L, RoomId = 12L },
            new { Id = 23L, ArrivalDate = new DateTime(2024, 9, 5), DayNumber = 3L, ClientId = 11L, RoomId = 12L },
            new { Id = 24L, ArrivalDate = new DateTime(2024, 9, 10), DayNumber = 4L, ClientId = 12L, RoomId = 12L });
    }
}
