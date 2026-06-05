using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfCourseRepository(DeaneryDbContext context)
    : EfGenericRepository<Course>(context), ICourseRepository
{
    protected override IQueryable<Course> Query => Context.Courses
        .Include(course => course.AcademicYear)
        .Include(course => course.DegreeProgram)
        .Include(course => course.Enrollments)
            .ThenInclude(student => student.DegreeProgram);
}
