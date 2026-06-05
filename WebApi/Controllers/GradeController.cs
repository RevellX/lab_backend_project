using AppCore.Dto;
using CoreApp.Repositories;
using CoreApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("/api/grades")]
public class GradesController(IGradeService service): ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllGrades(int page = 1, int size = 25)
    {
        return Ok(await service.FindAllGradesPaged(page, size));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetGrade(Guid id)
    {
        var dto = await service.FindByIdAsync(id);
        return Ok(dto);
    }
    
    [HttpGet("{studentId:guid}/grades")]
    [ProducesResponseType(typeof(IEnumerable<GradeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGrades([FromRoute] Guid studentId, int page = 1, int size = 25)
    {
        var student = await service.GetGradesPaged(studentId, page, size);
        var grades = student.Items;
        return Ok(grades);
    }

    [HttpPost("{studentId:guid}")]
    public async Task<IActionResult> AddGrade([FromRoute] Guid studentId, GradeCreateForStudentDto dto)
    {
        var result = await service.AddGradeForStudentAsync(studentId, dto);
        return CreatedAtAction(nameof(GetGrade), new { id = result.Id }, result);
    }

    [HttpPut("{studentId:guid}/grades/{gradeId:guid}")]
    public async Task<IActionResult> EditGrade([FromRoute] Guid studentId, [FromRoute] Guid gradeId, GradeUpdateDto dto)
    {
        var result = await service.UpdateGradeForStudentAsync(studentId, gradeId, dto);
        return Ok(result);
    }

    [HttpDelete("{studentId:guid}/grades/{gradeId:guid}")]
    public async Task<IActionResult> DeleteGrade([FromRoute] Guid studentId, [FromRoute] Guid gradeId)
    {
        await service.DeleteGradeForStudentAsync(studentId, gradeId);
        return NoContent();
    }
}
