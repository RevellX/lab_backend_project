using CoreApp.Entities;
using Infrastructure.Repositories;

namespace CoreApp.Repositories;

public class MemoryStudentRepository : MemoryGenericRepository<Student>, IStudentRepository
{
    public MemoryStudentRepository(): base()
    {
        var newGuid = Guid.NewGuid();
        _data.Add(newGuid, new Student()
        {
            Id = newGuid,
            FirstName = "Adam",
            LastName = "Nowak",
            Email = "adam.nowak@gmail.com",
            NationalId = "PL",
            AlbumId = "13205",
            YearOfStudy = 2,
            DegreeProgram = MemorySeedData.ComputerScience,
            ProgramName = MemorySeedData.ComputerScience.Name,
            EnrollmentYear = MemorySeedData.Summer2025
        });
        newGuid = Guid.NewGuid();
        _data.Add(newGuid, new Student()
        {
            Id = newGuid,
            FirstName = "Agnieszka",
            LastName = "Melon",
            Email = "aga.melon@gmail.com",
            NationalId = "PL",
            AlbumId = "13114",
            YearOfStudy = 3,
            DegreeProgram = MemorySeedData.Management,
            ProgramName = MemorySeedData.Management.Name,
            EnrollmentYear = MemorySeedData.Winter2025
        });
    }
    
    public Task<IEnumerable<Student>> FindByStudyYearAsync(int yearOfStudy)
    {
        return Task.FromResult(_data.Values.Where(s => s.YearOfStudy == yearOfStudy).AsEnumerable());    
    }

    public Task<IEnumerable<Student>> FindByDegreeProgramAsync(string degreeProgramCode)
    {
        return Task.FromResult(_data.Values.Where(s => s.DegreeProgram?.Code == degreeProgramCode).AsEnumerable());
    }

    public Task<Student> UpdateStatusAsync(StudentStatus status)
    {
        throw new NotImplementedException();
    }
}
