using CoreApp.Exceptions;

namespace Infrastructure.EntityFramework.Services;

using CoreApp.Repositories;
using CoreApp.Services;

public class EfLecturerService(IUniversityUnitOfWork unitOfWork) : ILecturerService
{
    public async Task<PagedResult<LecturerSummaryDto>> FindAllLecturersPaged(int page, int size)
    {
        var lecturers = await unitOfWork.Lecturers.FindPagedAsync(page, size);
        var items = lecturers.Items.Select(LecturerSummaryDto.FromEntity).ToList();
        return new PagedResult<LecturerSummaryDto>(items, lecturers.TotalCount, lecturers.Page, lecturers.PageSize);
    }

    public async Task<LecturerDetailDto> FindByIdAsync(Guid id)
    {
        var lecturer = await unitOfWork.Lecturers.FindByIdAsync(id);
        if (lecturer is null)
        {
            throw new LecturerNotFoundException($"Lecturer with ID {id} was not found.");
        }

        return LecturerDetailDto.FromEntity(lecturer);
    }

    public async Task<LecturerDetailDto> AddLecturerAsync(LecturerCreateDto lecturer)
    {
        var entity = LecturerCreateDto.ToEntity(lecturer);
        entity = await unitOfWork.Lecturers.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return LecturerDetailDto.FromEntity(entity);
    }

    public async Task<LecturerDetailDto> UpdateLecturerAsync(LecturerUpdateDto lecturer)
    {
        var entity = await unitOfWork.Lecturers.FindByIdAsync(lecturer.Id);
        if (entity is null)
        {
            throw new LecturerNotFoundException($"Lecturer with ID {lecturer.Id} was not found.");
        }

        entity.FirstName = lecturer.FirstName;
        entity.LastName = lecturer.LastName;
        entity.Email = lecturer.Email;
        entity.Title = lecturer.Title;
        entity.Faculty = lecturer.Faculty;

        entity = await unitOfWork.Lecturers.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return LecturerDetailDto.FromEntity(entity);
    }

    public async Task DeleteLecturerAsync(Guid id)
    {
        var lecturer = await unitOfWork.Lecturers.FindByIdAsync(id);
        if (lecturer is null)
        {
            throw new LecturerNotFoundException($"Lecturer with ID {id} was not found.");
        }

        await unitOfWork.Lecturers.RemoveByIdAsync(id);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<LecturerDetailDto> AssignCourseAsync(Guid lecturerId, Guid courseId)
    {
        var lecturer = await FindLecturerEntity(lecturerId);
        var course = await unitOfWork.Courses.FindByIdAsync(courseId);
        if (course is null)
        {
            throw new LecturerNotFoundException($"Course with ID {courseId} was not found.");
        }

        if (lecturer.TaughtCourses.All(taughtCourse => taughtCourse.Id != courseId))
        {
            lecturer.TaughtCourses.Add(course);
            lecturer = await unitOfWork.Lecturers.UpdateAsync(lecturer);
            await unitOfWork.SaveChangesAsync();
        }

        return LecturerDetailDto.FromEntity(lecturer);
    }

    public async Task<LecturerDetailDto> RemoveCourseAsync(Guid lecturerId, Guid courseId)
    {
        var lecturer = await FindLecturerEntity(lecturerId);
        var removedCount = lecturer.TaughtCourses.RemoveAll(course => course.Id == courseId);
        if (removedCount == 0)
        {
            throw new LecturerNotFoundException($"Course with ID {courseId} was not assigned to lecturer with ID {lecturerId}.");
        }

        lecturer = await unitOfWork.Lecturers.UpdateAsync(lecturer);
        await unitOfWork.SaveChangesAsync();
        return LecturerDetailDto.FromEntity(lecturer);
    }

    private async Task<CoreApp.Entities.Lecturer> FindLecturerEntity(Guid lecturerId)
    {
        var lecturer = await unitOfWork.Lecturers.FindByIdAsync(lecturerId);
        if (lecturer is null)
        {
            throw new LecturerNotFoundException($"Lecturer with ID {lecturerId} was not found.");
        }

        return lecturer;
    }
}
