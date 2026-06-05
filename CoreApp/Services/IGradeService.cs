using AppCore.Dto;
using CoreApp.Repositories;

namespace CoreApp.Services;

public interface IGradeService
{
    Task<PagedResult<GradeDto>> FindAllGradesPaged(int page, int size);
    Task<GradeDto> FindByIdAsync(Guid id);
    Task<GradeDto> AddGradeAsync(GradeCreateDto grade);
    Task<GradeDto> AddGradeForStudentAsync(Guid studentId, GradeCreateForStudentDto grade);
    Task<GradeDto> UpdateGradeForStudentAsync(Guid studentId, Guid gradeId, GradeUpdateDto grade);
    Task DeleteGradeForStudentAsync(Guid studentId, Guid gradeId);
    Task<PagedResult<GradeDto>> GetGradesPaged(Guid studentId, int page, int size);
}
