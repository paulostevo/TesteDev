using API.Business.DTOs;
using API.Business.Entities;
using API.Business.Exceptions;
using API.Business.Interfaces.Repositories;
using API.Business.Interfaces.Services;
using API.Business.Validation;

namespace API.Business.Services;

/// <summary>
/// Implements product business rules and orchestration.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllWithCategoryAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto> CreateAsync(ProductCreateUpdateDto dto)
    {
        await ValidateAsync(dto);

        var product = new Product
        {
            Name = dto.Name!.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        var created = await _productRepository.AddAsync(product);
        var createdWithCategory = await _productRepository.GetByIdWithCategoryAsync(created.Id);

        return MapToDto(createdWithCategory!);
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductCreateUpdateDto dto)
    {
        await ValidateAsync(dto);

        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Product not found.");

        product.Name = dto.Name!.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;

        await _productRepository.UpdateAsync(product);

        var updated = await _productRepository.GetByIdWithCategoryAsync(id);
        return MapToDto(updated!);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Product not found.");

        await _productRepository.DeleteAsync(product);
    }

    private async Task ValidateAsync(ProductCreateUpdateDto dto)
    {
        var errors = NameValidator.Validate(dto.Name);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        if (!await _categoryRepository.ExistsAsync(dto.CategoryId))
        {
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["CategoriaId"] = ["A categoria informada não existe."]
            });
        }
    }

    private static ProductDto MapToDto(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        Category = new CategoryDto
        {
            Id = product.Category.Id,
            Name = product.Category.Name,
            Description = product.Category.Description
        }
    };
}
