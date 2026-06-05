using CoreApp.Entities;
using CoreApp.Repositories;

namespace Infrastructure.Repositories;

public class MemoryDegreeProgramRepository : MemoryGenericRepository<DegreeProgram>, IDegreeProgramRepository
{
    public MemoryDegreeProgramRepository() : base()
    {
        _data.Add(MemorySeedData.ComputerScience.Id, MemorySeedData.ComputerScience);
        _data.Add(MemorySeedData.Management.Id, MemorySeedData.Management);
    }
}
