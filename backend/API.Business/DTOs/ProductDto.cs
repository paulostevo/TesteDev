namespace API.Business.DTOs;

/// <summary>
/// Represents a product returned by the API.
/// </summary>
public class ProductDto
{
    /// <summary>
    /// Product identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Product name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Linked category identifier.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Linked category details.
    /// </summary>
    public CategoryDto Category { get; set; } = null!;
}

/// <summary>
/// Payload used to create or update a product.
/// </summary>
public class ProductCreateUpdateDto
{
    /// <summary>
    /// Product name. Must contain at least 5 characters.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Optional product description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Identifier of the linked category.
    /// </summary>
    public int CategoryId { get; set; }
}
