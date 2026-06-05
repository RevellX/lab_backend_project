using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/lecturers")]
public class LecturersController(ILecturerService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllLecturers(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllLecturersPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetLecturer(Guid id)
    {
        return Ok(await service.FindByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(LecturerCreateDto dto)
    {
        var result = await service.AddLecturerAsync(dto);
        return CreatedAtAction(nameof(GetLecturer), new { id = result.Id }, result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(LecturerUpdateDto dto)
    {
        return Ok(await service.UpdateLecturerAsync(dto));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await service.DeleteLecturerAsync(id);
        return NoContent();
    }

    [HttpPost("{lecturerId:guid}/courses/{courseId:guid}")]
    public async Task<IActionResult> AssignCourse(Guid lecturerId, Guid courseId)
    {
        return Ok(await service.AssignCourseAsync(lecturerId, courseId));
    }

    [HttpDelete("{lecturerId:guid}/courses/{courseId:guid}")]
    public async Task<IActionResult> RemoveCourse(Guid lecturerId, Guid courseId)
    {
        return Ok(await service.RemoveCourseAsync(lecturerId, courseId));
    }
}
