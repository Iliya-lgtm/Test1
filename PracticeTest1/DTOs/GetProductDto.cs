namespace PracticeTest1.DTOs;

public class GetProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal StrickerPrice { get; set; }
    public GetProductTypeDto ProductType { get; set; } = new();
    public List<GetVendorDto> Vendors { get; set; } = [];
}