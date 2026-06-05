using AppCore.Dto;
using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/degree-programs")]
public class DegreeProgramsController(IDegreeProgramService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllDegreePrograms(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllDegreeProgramsPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDegreeProgram(Guid id)
    {
        var dto = await service.FindByIdAsync(id);
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DegreeProgramCreateDto dto)
    {
        var result = await service.AddDegreeProgramAsync(dto);
        return CreatedAtAction(nameof(GetDegreeProgram), new { id = result.Id }, result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(DegreeProgramUpdateDto dto)
    {
        var result = await service.UpdateDegreeProgramAsync(dto);
        return Ok(result);
    }
}
