using CozaStore.Models;
using Microsoft.EntityFrameworkCore;

namespace CozaStore.DAL
{
    public class CozaStoreDb : DbContext
    {
        public CozaStoreDb(DbContextOptions<CozaStoreDb> options) : base(options)
        {
        }

      public  DbSet<Product> Products { get; set; }
      public  DbSet<Category> Categories { get; set; }
      public  DbSet<ProductImage> ProductImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.Color)
                .HasConversion<int>();  // enum → int
            modelBuilder.Entity<Product>()
        .Property(p => p.Size)
        .HasConversion<int>(); // enum → string

        }

    }
}
