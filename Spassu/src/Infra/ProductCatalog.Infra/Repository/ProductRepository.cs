using Microsoft.EntityFrameworkCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infra.efcore;

namespace ProductCatalog.Infra.Repository
{
    public class ProductRepository
    : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(
            ProductDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);

            await _context.SaveChangesAsync();
        }

        public Task<Product?> GetByIdAsync(Guid id)
        {
            return _context.Products
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return _context.Products.ToListAsync();
        }
    }
}
