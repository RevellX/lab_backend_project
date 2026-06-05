using CoreApp.Entities;
using CoreApp.Repositories;
using Infrastructure.EntityFramework.Context;

namespace Infrastructure.EntityFramework.Repositories;

public class EfAcademicYearRepository(DeaneryDbContext context)
    : EfGenericRepository<AcademicYear>(context), IAcademicYearRepository
{
}
