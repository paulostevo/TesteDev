namespace API.Business.DTOs;

/// <summary>
/// Represents a category returned by the API.
/// </summary>
public class CategoryDto
{
    /// <summary>
    /// Category identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Category name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Optional category description.
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Payload used to create or update a category.
/// </summary>
public class CategoryCreateUpdateDto
{
    /// <summary>
    /// Category name. Must contain at least 5 characters.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Optional category description.
    /// </summary>
    public string? Description { get; set; }
}
