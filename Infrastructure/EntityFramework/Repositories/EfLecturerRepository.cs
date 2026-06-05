using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfLecturerRepository(DeaneryDbContext context)
    : EfGenericRepository<Lecturer>(context), ILecturerRepository
{
    protected override IQueryable<Lecturer> Query => Context.Lecturers
        .Include(lecturer => lecturer.TaughtCourses)
            .ThenInclude(course => course.AcademicYear)
        .Include(lecturer => lecturer.TaughtCourses)
            .ThenInclude(course => course.DegreeProgram)
        .Include(lecturer => lecturer.TaughtCourses)
            .ThenInclude(course => course.Enrollments)
            .ThenInclude(student => student.DegreeProgram);

    public async Task<IEnumerable<Lecturer>> FindByCourseAsync(Course course)
    {
        return await Query
            .Where(lecturer => lecturer.TaughtCourses.Any(taughtCourse => taughtCourse.Id == course.Id))
            .ToListAsync();
    }

    public async Task<IEnumerable<Lecturer>> FindByTitleAsync(string title)
    {
        return await Query
            .Where(lecturer => lecturer.Title == title)
            .ToListAsync();
    }

    public async Task<IEnumerable<Lecturer>> FindByFacultyAsync(string faculty)
    {
        return await Query
            .Where(lecturer => lecturer.Faculty == faculty)
            .ToListAsync();
    }
}
