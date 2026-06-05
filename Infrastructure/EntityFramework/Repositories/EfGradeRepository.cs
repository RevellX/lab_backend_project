using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfGradeRepository(DeaneryDbContext context)
    : EfGenericRepository<Grade>(context), IGradeRepository
{
    protected override IQueryable<Grade> Query => Context.Grades
        .Include(grade => grade.Student)
            .ThenInclude(student => student.DegreeProgram)
        .Include(grade => grade.Student)
            .ThenInclude(student => student.EnrollmentYear)
        .Include(grade => grade.Course)
            .ThenInclude(course => course.AcademicYear)
        .Include(grade => grade.Course)
            .ThenInclude(course => course.DegreeProgram)
        .Include(grade => grade.Lecturer)
        .Include(grade => grade.AcademicYear);

    public async Task<PagedResult<Grade>> FindAllPagedForStudent(Guid studentId, int page, int size)
    {
        var grades = Query.Where(grade => grade.StudentId == studentId);
        var totalCount = await grades.CountAsync();
        var items = await grades
            .OrderBy(grade => grade.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<Grade>(items, totalCount, page, size);
    }

    public async Task<IEnumerable<Grade>> FindAllForCourseAsync(Guid courseId)
    {
        return await Query
            .Where(grade => grade.CourseId == courseId)
            .ToListAsync();
    }
}
