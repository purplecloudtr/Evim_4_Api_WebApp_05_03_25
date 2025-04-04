using Evim_4_Api_WebApp.Entities;
using Evim_4_Api_WebApp.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Evim_4_Api_WebApp.Data
{
    public class Evim4DbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public Evim4DbContext(DbContextOptions<Evim4DbContext> options) : base(options) 
        { }

        public DbSet<Building> Buildings { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Country> Countries { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<HomeList> Homes { get; set; }

        public DbSet<HomeSaleDetail> HomeSaleDetails { get; set; }

        public DbSet<HomeSale> HomeSales { get; set; }

        public DbSet<ImageUrl> Images { get; set; }

        public DbSet<NHood> NHoods { get; set; }

        public DbSet<Situation> Situations { get; set; }

        public DbSet<Variety> Varieties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().
                Property(n => n.CustomerName).HasMaxLength(40);
            modelBuilder.Entity<HomeList>().
                Property(h => h.Address).HasMaxLength(100);
            modelBuilder.Entity<HomeList>().
                Property(h => h.IsDiscount).HasDefaultValue(true);
            modelBuilder.Entity<HomeList>().
                Property(h => h.IsLoan).HasDefaultValue(true);
            modelBuilder.Entity<HomeList>().
                Property(m => m.ImageUrl).HasDefaultValue(value: "default.jpg");  //"/images/homename.jpg"
           
            modelBuilder.Entity<HomeList>()
                .HasOne(h => h.Building)
                .WithMany(b => b.Homes)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<HomeList>()
                .HasOne(h => h.Variety)
                .WithMany(v => v.Homes)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<HomeList>()
                .HasOne(h => h.Situation)
                .WithMany(s => s.Homes)
                .OnDelete(DeleteBehavior.NoAction);
            

            modelBuilder.Entity<HomeList>()
            .HasMany(h => h.HomeSaleDetails)
            .WithOne()
            .HasForeignKey(h => h.HomeId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HomeList>()
            .HasMany(h => h.ImageUrls)
            .WithOne()
            .HasForeignKey(h => h.HomeId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HomeList>()
            .Property(h => h.Created)
            .HasDefaultValueSql("GETDATE()"); // Created alanı otomatik olarak ekleme sırasında atanır.

            modelBuilder.Entity<HomeList>()
                .Property(h => h.Updated)
                .HasDefaultValueSql("GETDATE()") // İlk ekleme sırasında atanır.
                .ValueGeneratedOnAddOrUpdate();  // Update işlemlerinde otomatik güncellenir.   



            modelBuilder.Entity<Country>().HasData(
                new Country { CountryId = 1, CountryName = "Türkiye" },
                 new Country { CountryId = 2, CountryName = "Canada" });

            modelBuilder.Entity<City>().HasData(
               new City { CityId = 1, CityName = "İstanbul", CountryId = 1 },  //CountryId = 1
               new City { CityId = 2, CityName = "Ankara", CountryId = 1 },    //CountryId = 1
               new City { CityId = 3, CityName = "Toronto", CountryId = 2 },   //CountryId = 2
               new City { CityId = 4, CityName = "Montreal", CountryId = 2 }); //CountryId = 2

            modelBuilder.Entity<NHood>().HasData(
               new NHood { NHoodId = 1, NHoodName = "Taksim", CityId = 1 },   //CityId = 1
               new NHood { NHoodId = 2, NHoodName = "Kızılay", CityId = 2 }, //CityId = 2
               new NHood { NHoodId = 3, NHoodName = "Downtown Toronto", CityId = 3 }, //CityId = 3
               new NHood { NHoodId = 4, NHoodName = "Old Montreal", CityId = 4 });   //CityId = 4

            modelBuilder.Entity<Building>().HasData(
            new Building { BuildingId = 1, BuildingName = "Galata Building", NHoodId=1 }, //NHoodId = 1
            new Building { BuildingId = 2, BuildingName = "Atalar Konutları", NHoodId = 2 },   // NHoodId = 2
            new Building { BuildingId = 3, BuildingName = "Canada Tower", NHoodId = 3 },    //NHoodId = 3
            new Building { BuildingId = 4, BuildingName = "Canada Montreal Tower", NHoodId = 4  });  //NHoodId = 4

            modelBuilder.Entity<Variety>().HasData(
            new Variety { VarietyId = 1, VarietyName = "House", },
            new Variety { VarietyId = 2, VarietyName = "Store", });


            modelBuilder.Entity<Situation>().HasData(
            new Situation { SituationId = 1, SitName = "For Sale" },
            new Situation { SituationId = 2, SitName = "For Rent" });

            modelBuilder.Entity<HomeList>().HasData(
            new HomeList
            {

                
                HomeId = 1,
                VarietyId = 1 ,
                BuildingId = 2,
                SituationId= 2,
                BuildingName = "Building",
                VarietyName = "Apartment",
                SituationName = "For Sale",
                
                NHoodName = "Taksim",
                CityName = "İstanbul",
                IsLoan = true,
                IsDiscount = true,
                Description = "Galata Apartments",
                Address = "Galata Apartmens No:1 Taksim İstanbul",
                Bathroom = 2,
                Room = 5,
                UserPhone = "+905555554444",
                Price = 20.000,
                UserName = "John Doe",
                UserEmail = "johndoe@gmail.com",




            },
            new HomeList
            {
                
               
                HomeId = 2,
                VarietyId = 2,
                BuildingId = 3,
                SituationId = 2,
                BuildingName = "Canada Tower",
                VarietyName = "House",
                SituationName = "For Rent",
                NHoodName = "Old Montreal",
                CityName = "Montreal",
                IsLoan = true,
                IsDiscount = false,
                Description = "Canada Buildings",
                Address = "Canada Buildings Field No:4-2K Downtown Toronto City",
                Bathroom = 3,
                Room = 4,
                UserPhone = "+1101200920020",
                Price = 15.000,
                UserName = "Susan Monroe",
                UserEmail = "susan@gmail.com",
                

            });

            modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Tim Burton",
                CustomerPassword = "123",
                CustomerEmail = "timburton@gmail.com",
                CustomerPhone = "+1104500920020",
                CustomerAddress = "USA Buildings No:1 NYC",

            });

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Data Source=HPTUGSAH\\MSSQL2019;Initial Catalog=Evim4Db;User ID=sa;Password=54321;Trust Server Certificate=True")
                //.UseSqlServer("data source=NOCVESASUS\\SQLEXPRESS; Initial Catalog=Evim4Db;Integrated Security=True;Trust Server Certificate=True")
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

    }
}

