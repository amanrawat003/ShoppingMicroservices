using System.ComponentModel.DataAnnotations;

namespace ProductService.DTOs;

public class UpdateProductDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int AvailableQuantity { get; set; }

    public string Category { get; set; } = string.Empty;
}