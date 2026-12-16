using Clean_arch.Domain.Orders;
using Clean_arch.Domain.OrdersAgg;
using Clean_arch.Domain.Products;
using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Infrastructure.Persistend.EF
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<OrderItem>().OwnsOne(b => b.Price);
            base.OnModelCreating(modelBuilder);
        }
    }
}
