using AppCore.Dto;
using CoreApp.Entities;
using CoreApp.Exceptions;

namespace Infrastructure.EntityFramework.Services;

using CoreApp.Repositories;
using CoreApp.Services;

public class EfGradeService(IUniversityUnitOfWork unitOfWork) : IGradeService
{
    public async Task<PagedResult<GradeDto>> FindAllGradesPaged(int page, int size)
    {
        var grades = await unitOfWork.Grades.FindPagedAsync(page, size);
        var items = grades.Items.Select(GradeDto.FromEntity).ToList();
        return new PagedResult<GradeDto>(items, grades.TotalCount, grades.Page, grades.PageSize);
    }

    public async Task<GradeDto> FindByIdAsync(Guid id)
    {
        var grade = await unitOfWork.Grades.FindByIdAsync(id);
        if (grade is null)
        {
            throw new GradeNotFoundException($"Grade with ID {id} was not found.");
        }

        return GradeDto.FromEntity(grade);
    }

    public async Task<GradeDto> AddGradeAsync(GradeCreateDto grade)
    {
        var entity = GradeCreateDto.ToEntity(grade);
        await SetGradeReferences(entity);

        entity = await unitOfWork.Grades.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return GradeDto.FromEntity(entity);
    }

    public async Task<GradeDto> AddGradeForStudentAsync(Guid studentId, GradeCreateForStudentDto grade)
    {
        var entity = GradeCreateForStudentDto.ToEntity(studentId, grade);
        await SetGradeReferences(entity);

        entity = await unitOfWork.Grades.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return GradeDto.FromEntity(entity);
    }

    public async Task<GradeDto> UpdateGradeForStudentAsync(Guid studentId, Guid gradeId, GradeUpdateDto grade)
    {
        var entity = await FindGradeForStudent(studentId, gradeId);

        entity.Date = grade.Date;
        entity.GradeType = Enum.Parse<GradeType>(grade.GradeType, ignoreCase: true);
        entity.GradeValue = grade.GradeValue;

        entity = await unitOfWork.Grades.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return GradeDto.FromEntity(entity);
    }

    public async Task DeleteGradeForStudentAsync(Guid studentId, Guid gradeId)
    {
        _ = await FindGradeForStudent(studentId, gradeId);
        await unitOfWork.Grades.RemoveByIdAsync(gradeId);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<PagedResult<GradeDto>> GetGradesPaged(Guid studentId, int page, int size)
    {
        var student = await unitOfWork.Students.FindByIdAsync(studentId);
        if (student is null)
        {
            throw new GradeNotFoundException($"Student with ID {studentId} was not found.");
        }

        var grades = await unitOfWork.Grades.FindAllPagedForStudent(studentId, page, size);
        var items = grades.Items.Select(GradeDto.FromEntity).ToList();
        return new PagedResult<GradeDto>(items, grades.TotalCount, grades.Page, grades.PageSize);
    }

    private async Task<Grade> FindGradeForStudent(Guid studentId, Guid gradeId)
    {
        var student = await unitOfWork.Students.FindByIdAsync(studentId);
        if (student is null)
        {
            throw new GradeNotFoundException($"Student with ID {studentId} was not found.");
        }

        var grade = await unitOfWork.Grades.FindByIdAsync(gradeId);
        if (grade is null || grade.StudentId != studentId)
        {
            throw new GradeNotFoundException($"Grade with ID {gradeId} was not found for student with ID {studentId}.");
        }

        return grade;
    }

    private async Task SetGradeReferences(Grade grade)
    {
        grade.Student = await unitOfWork.Students.FindByIdAsync(grade.StudentId)
            ?? throw new GradeNotFoundException($"Student with ID {grade.StudentId} was not found.");

        grade.Course = await unitOfWork.Courses.FindByIdAsync(grade.CourseId)
            ?? throw new GradeNotFoundException($"Course with ID {grade.CourseId} was not found.");

        if (grade.LecturerId.HasValue)
        {
            grade.Lecturer = await unitOfWork.Lecturers.FindByIdAsync(grade.LecturerId.Value)
                ?? throw new GradeNotFoundException($"Lecturer with ID {grade.LecturerId} was not found.");
        }

        if (grade.AcademicYearId.HasValue)
        {
            grade.AcademicYear = await unitOfWork.AcademicYears.FindByIdAsync(grade.AcademicYearId.Value)
                ?? throw new GradeNotFoundException($"Academic year with ID {grade.AcademicYearId} was not found.");
        }
    }
}
