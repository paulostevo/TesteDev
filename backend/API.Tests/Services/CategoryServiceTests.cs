using API.Business.DTOs;
using API.Business.Entities;
using API.Business.Exceptions;
using API.Business.Interfaces.Repositories;
using API.Business.Services;
using Moq;

namespace API.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock = new();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateCategory_WhenPayloadIsValid()
    {
        var dto = new CategoryCreateUpdateDto
        {
            Name = "Electronics",
            Description = "Electronic products"
        };

        _repositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category category) =>
            {
                category.Id = 1;
                return category;
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.Id);
        Assert.Equal("Electronics", result.Name);
        _repositoryMock.Verify(repository => repository.AddAsync(It.IsAny<Category>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenNameIsInvalid()
    {
        var dto = new CategoryCreateUpdateDto { Name = "Test" };

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenCategoryDoesNotExist()
    {
        var dto = new CategoryCreateUpdateDto { Name = "Electronics" };

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(999))
            .ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(999, dto));
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowConflictException_WhenCategoryHasProducts()
    {
        var category = new Category
        {
            Id = 1,
            Name = "Electronics",
            Products = [new Product { Id = 10, Name = "Notebook Pro" }]
        };

        _repositoryMock
            .Setup(repository => repository.GetByIdWithProductsAsync(1))
            .ReturnsAsync(category);

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _service.DeleteAsync(1));

        Assert.Equal("Não é possível excluir uma categoria que possua produtos vinculados.", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteCategory_WhenThereAreNoProducts()
    {
        var category = new Category
        {
            Id = 1,
            Name = "Electronics"
        };

        _repositoryMock
            .Setup(repository => repository.GetByIdWithProductsAsync(1))
            .ReturnsAsync(category);

        await _service.DeleteAsync(1);

        _repositoryMock.Verify(repository => repository.DeleteAsync(category), Times.Once);
    }
}
