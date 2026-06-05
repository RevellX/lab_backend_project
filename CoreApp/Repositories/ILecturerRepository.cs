using CoreApp.Entities;

namespace CoreApp.Repositories;

public interface ILecturerRepository : IGenericRepositoryAsync<Lecturer>
{
    Task<IEnumerable<Lecturer>> FindByCourseAsync(Course course);
    Task<IEnumerable<Lecturer>> FindByTitleAsync(string title);
    Task<IEnumerable<Lecturer>> FindByFacultyAsync(string faculty);
}