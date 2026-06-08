using PracticeTest1.DTOs;

namespace PracticeTest1.Services;

public interface IDbService
{
    Task<List<GetMakerDto>> GetMakersAsync(string? name);
    Task<int> CreateMakerAsync(CreateMakerDto dto);
}