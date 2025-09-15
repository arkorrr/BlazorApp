using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Components.Models;

public class Product
{
    [Required]
    public string Name { get; set; }
    [Required]
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
}