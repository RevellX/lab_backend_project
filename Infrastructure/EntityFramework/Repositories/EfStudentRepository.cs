using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Repositories;

public class EfStudentRepository(DeaneryDbContext context)
    : EfGenericRepository<Student>(context), IStudentRepository
{
    protected override IQueryable<Student> Query => Context.Students
        .Include(student => student.DegreeProgram)
        .Include(student => student.EnrollmentYear);

    public async Task<IEnumerable<Student>> FindByStudyYearAsync(int yearOfStudy)
    {
        return await Query
            .Where(student => student.YearOfStudy == yearOfStudy)
            .ToListAsync();
    }

    public async Task<IEnumerable<Student>> FindByDegreeProgramAsync(string degreeProgramCode)
    {
        return await Query
            .Where(student => student.DegreeProgram != null && student.DegreeProgram.Code == degreeProgramCode)
            .ToListAsync();
    }

    public Task<Student> UpdateStatusAsync(StudentStatus status)
    {
        throw new NotImplementedException();
    }
}
