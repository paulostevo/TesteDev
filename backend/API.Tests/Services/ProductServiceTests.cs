using API.Business.DTOs;
using API.Business.Entities;
using API.Business.Exceptions;
using API.Business.Interfaces.Repositories;
using API.Business.Services;
using Moq;

namespace API.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_productRepositoryMock.Object, _categoryRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct_WhenPayloadIsValid()
    {
        var dto = new ProductCreateUpdateDto
        {
            Name = "Notebook Pro",
            Description = "Professional notebook",
            Price = 4599.90m,
            CategoryId = 1
        };

        var category = new Category { Id = 1, Name = "Electronics" };

        _categoryRepositoryMock
            .Setup(repository => repository.ExistsAsync(1))
            .ReturnsAsync(true);

        _productRepositoryMock
            .Setup(repository => repository.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.Id = 10;
                return product;
            });

        _productRepositoryMock
            .Setup(repository => repository.GetByIdWithCategoryAsync(10))
            .ReturnsAsync(new Product
            {
                Id = 10,
                Name = dto.Name!,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = 1,
                Category = category
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result.Id);
        Assert.Equal("Notebook Pro", result.Name);
        Assert.Equal("Electronics", result.Category.Name);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenCategoryDoesNotExist()
    {
        var dto = new ProductCreateUpdateDto
        {
            Name = "Notebook Pro",
            Price = 100,
            CategoryId = 99
        };

        _categoryRepositoryMock
            .Setup(repository => repository.ExistsAsync(99))
            .ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(dto));

        Assert.True(exception.Errors.ContainsKey("CategoriaId"));
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        _productRepositoryMock
            .Setup(repository => repository.GetByIdAsync(999))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(999));
    }
}
