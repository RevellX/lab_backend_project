using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;
using Infrastructure.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.EntityFramework.UnitOfWork;

public sealed class EfUniversityUnitOfWork(DeaneryDbContext context) : IUniversityUnitOfWork
{
    private readonly IStudentRepository _students = new EfStudentRepository(context);
    private readonly ILecturerRepository _lecturers = new EfLecturerRepository(context);
    private readonly IGradeRepository _grades = new EfGradeRepository(context);
    private readonly ICourseRepository _courses = new EfCourseRepository(context);
    private readonly IDegreeProgramRepository _degreePrograms = new EfDegreeProgramRepository(context);
    private readonly IAcademicYearRepository _academicYears = new EfAcademicYearRepository(context);
    private IDbContextTransaction? _currentTransaction;

    public IStudentRepository Students => _students;
    public ILecturerRepository Lecturers => _lecturers;
    public IGradeRepository Grades => _grades;
    public ICourseRepository Courses => _courses;
    public IDegreeProgramRepository DegreePrograms => _degreePrograms;
    public IAcademicYearRepository AcademicYears => _academicYears;

    public Task<int> SaveChangesAsync()
    {
        return context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        if (_currentTransaction is not null)
        {
            return;
        }

        _currentTransaction = await context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_currentTransaction is null)
        {
            return;
        }

        await _currentTransaction.CommitAsync();
        await _currentTransaction.DisposeAsync();
        _currentTransaction = null;
    }

    public async Task RollbackTransactionAsync()
    {
        if (_currentTransaction is null)
        {
            return;
        }

        await _currentTransaction.RollbackAsync();
        await _currentTransaction.DisposeAsync();
        _currentTransaction = null;
    }

    public async ValueTask DisposeAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
        }

        await context.DisposeAsync();
    }
}
