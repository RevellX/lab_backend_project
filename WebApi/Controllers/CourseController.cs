using AppCore.Dto;
using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/courses")]
public class CoursesController(ICourseService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllCourses(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllCoursesPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCourse(Guid id)
    {
        var dto = await service.FindByIdAsync(id);
        return Ok(dto);
    }

    [HttpGet("{id:guid}/report")]
    public async Task<IActionResult> GetCourseReport(Guid id)
    {
        return Ok(await service.GetCourseReportAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CourseCreateDto dto)
    {
        var result = await service.AddCourseAsync(dto);
        return CreatedAtAction(nameof(GetCourse), new { id = result.Id }, result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CourseUpdateDto dto)
    {
        var result = await service.UpdateCourseAsync(dto);
        return Ok(result);
    }

    [HttpPost("{courseId:guid}/students/{studentId:guid}")]
    public async Task<IActionResult> AssignStudent(Guid courseId, Guid studentId)
    {
        return Ok(await service.AssignStudentAsync(courseId, studentId));
    }

    [HttpDelete("{courseId:guid}/students/{studentId:guid}")]
    public async Task<IActionResult> RemoveStudent(Guid courseId, Guid studentId)
    {
        return Ok(await service.RemoveStudentAsync(courseId, studentId));
    }
}
