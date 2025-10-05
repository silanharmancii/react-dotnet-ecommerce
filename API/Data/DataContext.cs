using API.Entity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
        new List<Product>
        {
            new Product{Id=1, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="1.jpg", Price=12000, IsActive=true, Stock=100  },
            new Product{Id=2, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="2.jpg", Price=12000, IsActive=true, Stock=100  },
            new Product{Id=3, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="3.jpg", Price=12000, IsActive=true, Stock=100  },
            new Product{Id=4, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="4.jpg", Price=12000, IsActive=false, Stock=100  },
            new Product{Id=5, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="5.jpg", Price=12000, IsActive=true, Stock=100  },
            new Product{Id=6, Name="Iphone 16", Description="Mobile Phone Desciription", ImageURL="6.jpg", Price=12000, IsActive=true, Stock=100  },
        });
    }

}