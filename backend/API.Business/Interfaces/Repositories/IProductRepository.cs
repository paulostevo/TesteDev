using API.Business.Entities;

namespace API.Business.Interfaces.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task<bool> ExistsAsync(int id);
}
