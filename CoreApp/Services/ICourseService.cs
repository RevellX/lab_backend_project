using AppCore.Dto;
using CoreApp.Repositories;

namespace CoreApp.Services;

public interface ICourseService
{
    Task<PagedResult<CourseDto>> FindAllCoursesPaged(int page, int size);
    Task<CourseDto> FindByIdAsync(Guid id);
    Task<CourseReportDto> GetCourseReportAsync(Guid courseId);
    Task<CourseDto> AddCourseAsync(CourseCreateDto course);
    Task<CourseDto> UpdateCourseAsync(CourseUpdateDto course);
    Task<CourseDto> AssignStudentAsync(Guid courseId, Guid studentId);
    Task<CourseDto> RemoveStudentAsync(Guid courseId, Guid studentId);
}
