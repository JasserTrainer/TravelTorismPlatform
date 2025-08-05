using Microsoft.EntityFrameworkCore;
using Mysqlx.Crud;
using TravelTorismPlatform.Models;
using Order = TravelTorismPlatform.Models.Order;

namespace TravelTorismPlatform.Context
{
    public class TorismTripDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Models.Order> Orders { get; set; }
        public DbSet<OrderTrip> OrderTripEmployees { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Testimoial> Testimoials { get; set; }
        public DbSet<Visits> Visits { get; set; }

        public TorismTripDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Shared Configurations for All Entities
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var entity = modelBuilder.Entity(entityType.ClrType);

                // Primary Key
                entity.HasKey("Id");
                entity.Property<int>("Id").UseIdentityColumn();

                // IsDeleted
                if (entityType.FindProperty("IsDeleted") != null)
                {
                    entity.Property<bool>("IsDeleted")
                        .HasDefaultValue(false);
                }
            }

            // User Entity
            modelBuilder.Entity<User>()
                .ToTable("Users")
                .HasIndex(u => u.Email)
                .IsUnique();

            // Trip Entity
            modelBuilder.Entity<Trip>()
                .ToTable("Trips")
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category Entity
            modelBuilder.Entity<Category>()
                .ToTable("Categories");

            // Order Entity
            modelBuilder.Entity<Models.Order>()
                .ToTable("Orders")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Testimoial>()
               .ToTable("Testimoials")
               .HasOne<User>()
               .WithMany()
               .HasForeignKey(o => o.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne<PaymentMethod>()
                .WithMany()
                .HasForeignKey(o => o.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderTripEmployee Entity
            modelBuilder.Entity<OrderTrip>()
                .ToTable("OrderTrips")
                .HasOne<Order>()
                .WithMany()
                .HasForeignKey(ose => ose.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderTrip>()
                .HasOne<Trip>()
                .WithMany()
                .HasForeignKey(ose => ose.TripId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentMethod Entity
            modelBuilder.Entity<PaymentMethod>()
                .ToTable("PaymentMethods");


            // Seed Data (Optional)
            SeedData(modelBuilder);
        }


        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Ahmad",
                    LastName = "Ali",
                    Email = "ahmad.ali@example.com",
                    Password = "hashedpassword1", // Replace with actual hashed password
                    Phone = "+962790123456",
                    CountryCode = "JO",
                    Nationality = "Jordanian",
                    UserType = "Admin",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new User
                {
                    Id = 2,
                    FirstName = "Obada",
                    LastName = "Saleh",
                    Email = "obada.saleh@example.com",
                    Password = "hashedpassword2",
                    Phone = "+962790654321",
                    CountryCode = "SY",
                    Nationality = "Syrian",
                    UserType = "Customer",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                   new Category
                   {
                       Id = 1,
                       Name = "Historical Tours",
                       Description = "Explore archaeological sites and historical landmarks.",
                       Image = "historical_tours.jpg",
                       CreationDate = DateTime.UtcNow,
                       IsDeleted = false
                   },
                   new Category
                   {
                       Id = 2,
                       Name = "Recreational Tours",
                       Description = "Enjoy fun activities at parks and entertainment venues.",
                       Image = "recreational_tours.jpg",
                       CreationDate = DateTime.UtcNow,
                       IsDeleted = false
                   },
                   new Category
                   {
                       Id = 3,
                       Name = "Cruise Tours",
                       Description = "Discover islands and beaches through sea cruises.",
                       Image = "cruise_tours.jpg",
                       CreationDate = DateTime.UtcNow,
                       IsDeleted = false
                   },
                   new Category
                   {
                       Id = 4,
                       Name = "Adventure Programs",
                       Description = "Engage in adventurous activities like mountain climbing and cycling.",
                       Image = "adventure_programs.jpg",
                       CreationDate = DateTime.UtcNow,
                       IsDeleted = false
                   }
               );

            // Seed Trips
            modelBuilder.Entity<Trip>().HasData(
                new Trip
                {
                    Id = 1,
                    Name = "Petra Historical Tour",
                    Description = "A guided tour exploring the ancient city of Petra.",
                    Image = "petra_tour.jpg",
                    Price = 120.0f,
                    Unit = "Per Person",
                    CategoryId = 1, // Historical Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 2,
                    Name = "Jerash Ruins Tour",
                    Description = "Visit the well-preserved Roman ruins in Jerash.",
                    Image = "jerash_ruins.jpg",
                    Price = 90.0f,
                    Unit = "Per Person",
                    CategoryId = 1, // Historical Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 3,
                    Name = "Amusement Park Adventure",
                    Description = "Full-day pass to the largest amusement park in the region.",
                    Image = "amusement_park.jpg",
                    Price = 70.0f,
                    Unit = "Per Person",
                    CategoryId = 2, // Recreational Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 4,
                    Name = "Water Park Experience",
                    Description = "Enjoy water rides and pools at the best water park.",
                    Image = "water_park.jpg",
                    Price = 50.0f,
                    Unit = "Per Person",
                    CategoryId = 2, // Recreational Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 5,
                    Name = "Red Sea Cruise",
                    Description = "Explore the Red Sea on a luxury cruise with meals included.",
                    Image = "red_sea_cruise.jpg",
                    Price = 250.0f,
                    Unit = "Per Person",
                    CategoryId = 3, // Cruise Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 6,
                    Name = "Island Hopping Tour",
                    Description = "Visit beautiful islands and enjoy snorkeling and diving.",
                    Image = "island_hopping.jpg",
                    Price = 300.0f,
                    Unit = "Per Person",
                    CategoryId = 3, // Cruise Tours
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 7,
                    Name = "Rock Climbing Adventure",
                    Description = "Conquer challenging rock formations with expert guides.",
                    Image = "rock_climbing.jpg",
                    Price = 150.0f,
                    Unit = "Per Person",
                    CategoryId = 4, // Adventure Programs
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Trip
                {
                    Id = 8,
                    Name = "Desert Safari Adventure",
                    Description = "Experience the thrill of a 4x4 desert safari and camel rides.",
                    Image = "desert_safari.jpg",
                    Price = 200.0f,
                    Unit = "Per Person",
                    CategoryId = 4, // Adventure Programs
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // Seed PaymentMethods
            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod
                {
                    Id = 1,
                    VisaNumber = "4111111111111111",
                    Code = "123",
                    ExpireDate = new DateTime(2025, 12, 31),
                    Balance = 5000.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new PaymentMethod
                {
                    Id = 2,
                    VisaNumber = "5555555555554444",
                    Code = "456",
                    ExpireDate = new DateTime(2026, 06, 30),
                    Balance = 3000.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new PaymentMethod
                {
                    Id = 3,
                    VisaNumber = "6011000990139424",
                    Code = "789",
                    ExpireDate = new DateTime(2024, 11, 15),
                    Balance = 10500.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new PaymentMethod
                {
                    Id = 4,
                    VisaNumber = "3530111333300000",
                    Code = "101",
                    ExpireDate = new DateTime(2027, 04, 20),
                    Balance = 7000000.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );
        }
    }
}
