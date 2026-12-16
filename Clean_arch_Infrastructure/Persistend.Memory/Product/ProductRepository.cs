using Clean_arch.Domain.ProductsAgg;
using Clean_arch.Infrastructure.Persistend.EF;
using Microsoft.EntityFrameworkCore;

namespace Clean_arch_Infrastructure.Persistend.Memory.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Clean_arch.Domain.Products.Product product)
        {
            _context.Add(product);
        }

        public async Task<Clean_arch.Domain.Products.Product> GetById(long id)
        {
            return await _context.Products.FirstOrDefaultAsync(f => f.Id == id);
        }

        public bool IsProductExist(long id)
        {
            return _context.Products.Any(f => f.Id == id);
        }

        public void Remove(Clean_arch.Domain.Products.Product product)
        {
            _context.Remove(product);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(Clean_arch.Domain.Products.Product product)
        {
            _context.Update(product);
        }
    }
}
