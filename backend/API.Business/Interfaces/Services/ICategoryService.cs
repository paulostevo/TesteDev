using API.Business.DTOs;

namespace API.Business.Interfaces.Services;

/// <summary>
/// Defines business operations for category management.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Returns all categories ordered by name.
    /// </summary>
    Task<IEnumerable<CategoryDto>> GetAllAsync();

    /// <summary>
    /// Creates a new category.
    /// </summary>
    Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto);

    /// <summary>
    /// Updates an existing category.
    /// </summary>
    Task<CategoryDto> UpdateAsync(int id, CategoryCreateUpdateDto dto);

    /// <summary>
    /// Deletes a category when it has no linked products.
    /// </summary>
    Task DeleteAsync(int id);
}
