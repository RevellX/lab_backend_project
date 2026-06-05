using CoreApp.Entities;
using CoreApp.Repositories;

namespace Infrastructure.Repositories;

public class MemoryAcademicYearRepository : MemoryGenericRepository<AcademicYear>, IAcademicYearRepository
{
    public MemoryAcademicYearRepository() : base()
    {
        _data.Add(MemorySeedData.Summer2025.Id, MemorySeedData.Summer2025);
        _data.Add(MemorySeedData.Winter2025.Id, MemorySeedData.Winter2025);
        _data.Add(MemorySeedData.Summer2026.Id, MemorySeedData.Summer2026);
        _data.Add(MemorySeedData.Winter2026.Id, MemorySeedData.Winter2026);
    }
}