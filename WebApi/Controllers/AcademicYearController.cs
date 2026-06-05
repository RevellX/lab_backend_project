using AppCore.Dto;
using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/academic-years")]
public class AcademicYearsController(IAcademicYearService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAcademicYears(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllAcademicYearsPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAcademicYear(Guid id)
    {
        var dto = await service.FindByIdAsync(id);
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AcademicYearCreateDto dto)
    {
        var result = await service.AddAcademicYearAsync(dto);
        return CreatedAtAction(nameof(GetAcademicYear), new { id = result.Id }, result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(AcademicYearUpdateDto dto)
    {
        var result = await service.UpdateAcademicYearAsync(dto);
        return Ok(result);
    }
}
