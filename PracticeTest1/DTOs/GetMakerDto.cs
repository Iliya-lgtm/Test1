namespace PracticeTest1.DTOs;

public class GetMakerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<GetProductDto> Products { get; set; } = [];
}