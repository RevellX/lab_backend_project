using CoreApp.Entities;
using Infrastructure.Repositories;

namespace CoreApp.Repositories;

public class MemoryLecturerRepository : MemoryGenericRepository<Lecturer>, ILecturerRepository
{
    public MemoryLecturerRepository() : base()
    {
        var lecturer = new Lecturer()
        {
            FirstName = "Marek",
            LastName = "Rosa",
            Email = "marek.rosa@gmail.com",
            NationalId = "PL",
            Title = "Doctor",
            Faculty = "Math",
            TaughtCourses = new List<Course>()
        };
        _data.Add(lecturer.Id, lecturer);

        lecturer = new Lecturer()
        {
            FirstName = "Weronika",
            LastName = "Wrona",
            Email = "we-wrona@gmail.com",
            NationalId = "PL",
            Title = "Engineer",
            Faculty = "Mechanics",
            TaughtCourses = new List<Course>()
        };
        _data.Add(lecturer.Id, lecturer);
    }
    
    public Task<IEnumerable<Lecturer>> FindByCourseAsync(Course course)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Lecturer>> FindByTitleAsync(string title)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Lecturer>> FindByFacultyAsync(string faculty)
    {
        throw new NotImplementedException();
    }
}
