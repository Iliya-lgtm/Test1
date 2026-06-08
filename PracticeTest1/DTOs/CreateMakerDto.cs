namespace PracticeTest1.DTOs;

public class CreateMakerDto
{
    public string Name { get; set; } = string.Empty;
    public List<CreateProductDto> Products { get; set; } = [];
}