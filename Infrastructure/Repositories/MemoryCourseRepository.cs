using CoreApp.Entities;
using CoreApp.Repositories;

namespace Infrastructure.Repositories;

public class MemoryCourseRepository : MemoryGenericRepository<Course>, ICourseRepository
{
    public MemoryCourseRepository() : base()
    {
        _data.Add(MemorySeedData.DotNetProgramming.Id, MemorySeedData.DotNetProgramming);
        _data.Add(MemorySeedData.SQLDatabases.Id, MemorySeedData.SQLDatabases);
        _data.Add(MemorySeedData.Speech.Id, MemorySeedData.Speech);
    }
}

