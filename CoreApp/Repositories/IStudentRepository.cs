using CoreApp.Entities;

namespace CoreApp.Repositories;

public interface IStudentRepository : IGenericRepositoryAsync<Student>
{
    Task<IEnumerable<Student>> FindByStudyYearAsync(int yearOfStudy);
    Task<IEnumerable<Student>> FindByDegreeProgramAsync(string degreeProgramCode);
    Task<Student> UpdateStatusAsync(StudentStatus status);
}