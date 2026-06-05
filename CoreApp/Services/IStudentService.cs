namespace CoreApp.Services;

using AppCore.Dto;
using Entities;
using Repositories;

public interface IStudentService
{
    Task<PagedResult<StudentSummaryDto>> FindAllStudentsPaged(int page, int size);
    Task<Student> FindByIdAsync(Guid id);
    Task<StudentDetailDto> AddStudentAsync(StudentCreateDto student);
    Task<StudentDetailDto> UpdateStudentAsync(StudentUpdateDto student);
    Task<GradeDto> AddGrade(Guid studentId, GradeCreateDto gradeCreateDto);
}