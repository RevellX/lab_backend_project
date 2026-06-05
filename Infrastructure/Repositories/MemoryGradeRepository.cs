using CoreApp.Entities;
using CoreApp.Repositories;

namespace Infrastructure.Repositories;

public class MemoryGradeRepository : MemoryGenericRepository<Grade>, IGradeRepository
{
    public MemoryGradeRepository() : base()
    {
    }

    public Task<PagedResult<Grade>> FindAllPagedForStudent(Guid studentId, int  page, int size)
    {
        var studentGrades = _data.Values
            .Where(grade => grade.StudentId == studentId)
            .ToList();

        var totalCount = studentGrades.Count;
        var items = studentGrades
            .Skip((page - 1) * size)
            .Take(size)
            .ToList();
        var result = new PagedResult<Grade>(items, totalCount, page, size);
        return Task.FromResult(result);
    }

    public Task<IEnumerable<Grade>> FindAllForCourseAsync(Guid courseId)
    {
        var courseGrades = _data.Values
            .Where(grade => grade.CourseId == courseId)
            .ToList();

        return Task.FromResult(courseGrades.AsEnumerable());
    }
}
