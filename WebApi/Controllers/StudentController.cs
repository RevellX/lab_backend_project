using AppCore.Dto;
using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/students")]
public class StudentsController(IStudentService service): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllStudents(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllStudentsPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetStudent(Guid id)
    {
        return Ok(await service.FindByIdAsync(id));
    }

    [HttpPut]
    public async Task<IActionResult> Update(StudentUpdateDto dto)
    {
        return Ok(await service.UpdateStudentAsync(dto));
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(StudentCreateDto dto)
    {
        var result = await service.AddStudentAsync(dto);
        return CreatedAtAction(nameof(GetStudent), new { id = result.Id }, result);
    }
}
