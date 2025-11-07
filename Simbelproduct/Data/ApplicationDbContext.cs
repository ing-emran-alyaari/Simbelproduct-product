using Microsoft.EntityFrameworkCore;
using Simbelproduct.Models;

namespace Simbelproduct.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext()
        {
            
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)     
        {
        }

        public DbSet<Product> Product { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<ProductImagescs> ProductsImagescs { get; set; }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer();
        //}
    }
}
