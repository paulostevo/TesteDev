using API.Business.DTOs;
using API.Business.Entities;
using API.Business.Exceptions;
using API.Business.Interfaces.Repositories;
using API.Business.Interfaces.Services;
using API.Business.Validation;

namespace API.Business.Services;

/// <summary>
/// Implements category business rules and orchestration.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(MapToDto);
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto)
    {
        ValidateName(dto.Name);

        var category = new Category
        {
            Name = dto.Name!.Trim(),
            Description = dto.Description?.Trim()
        };

        var created = await _repository.AddAsync(category);
        return MapToDto(created);
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryCreateUpdateDto dto)
    {
        ValidateName(dto.Name);

        var category = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Category not found.");

        category.Name = dto.Name!.Trim();
        category.Description = dto.Description?.Trim();

        await _repository.UpdateAsync(category);

        return MapToDto(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _repository.GetByIdWithProductsAsync(id)
            ?? throw new NotFoundException("Category not found.");

        if (category.Products.Count > 0)
        {
            throw new ConflictException("Não é possível excluir uma categoria que possua produtos vinculados.");
        }

        await _repository.DeleteAsync(category);
    }

    private static void ValidateName(string? name)
    {
        var errors = NameValidator.Validate(name);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private static CategoryDto MapToDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description
    };
}
