using Microsoft.AspNetCore.Mvc;
using PracticeTest1.DTOs;
using PracticeTest1.Exceptions;
using PracticeTest1.Services;

namespace PracticeTest1.Controllers;

[ApiController]
[Route("api/makers")]
public class MakersController : ControllerBase
{
    private readonly IDbService _dbService;

    public MakersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMakers([FromQuery] string? name)
    {
        var result = await _dbService.GetMakersAsync(name);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMaker([FromBody] CreateMakerDto dto)
    {
        try
        {
            var id = await _dbService.CreateMakerAsync(dto);
            return Created($"api/makers/{id}", new { id });
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}