using CoreApp.Entities;
using CoreApp.Repositories;

namespace CoreApp.Services;

public interface ILecturerService
{
    Task<PagedResult<LecturerSummaryDto>> FindAllLecturersPaged(int page, int size);
    Task<LecturerDetailDto> FindByIdAsync(Guid id);
    Task<LecturerDetailDto> AddLecturerAsync(LecturerCreateDto lecturer);
    Task<LecturerDetailDto> UpdateLecturerAsync(LecturerUpdateDto lecturer);
    Task DeleteLecturerAsync(Guid id);
    Task<LecturerDetailDto> AssignCourseAsync(Guid lecturerId, Guid courseId);
    Task<LecturerDetailDto> RemoveCourseAsync(Guid lecturerId, Guid courseId);
}
