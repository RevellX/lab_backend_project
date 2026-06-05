using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfDegreeProgramRepository(DeaneryDbContext context)
    : EfGenericRepository<DegreeProgram>(context), IDegreeProgramRepository
{
}
