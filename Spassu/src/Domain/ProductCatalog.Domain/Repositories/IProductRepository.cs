using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Domain.Repositories
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);

        Task UpdateAsync(Product product);

        Task DeleteAsync(Product product);

        Task<Product?> GetByIdAsync(Guid id);

        Task<List<Product>> GetAllAsync();
    }
}