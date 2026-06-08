namespace PracticeTest1.DTOs;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal StrickerPrice { get; set; }
    public string Type { get; set; } = string.Empty;
}