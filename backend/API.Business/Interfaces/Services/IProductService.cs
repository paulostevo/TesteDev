using API.Business.DTOs;

namespace API.Business.Interfaces.Services;

/// <summary>
/// Defines business operations for product management.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Returns all products including the linked category.
    /// </summary>
    Task<IEnumerable<ProductDto>> GetAllAsync();

    /// <summary>
    /// Creates a new product.
    /// </summary>
    Task<ProductDto> CreateAsync(ProductCreateUpdateDto dto);

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    Task<ProductDto> UpdateAsync(int id, ProductCreateUpdateDto dto);

    /// <summary>
    /// Deletes a product by identifier.
    /// </summary>
    Task DeleteAsync(int id);
}
