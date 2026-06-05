using AppCore.Dto;
using CoreApp.Exceptions;

namespace Infrastructure.EntityFramework.Services;

using CoreApp.Repositories;
using CoreApp.Services;

public class EfAcademicYearService(IUniversityUnitOfWork unitOfWork) : IAcademicYearService
{
    public async Task<PagedResult<AcademicYearDto>> FindAllAcademicYearsPaged(int page, int size)
    {
        var academicYears = await unitOfWork.AcademicYears.FindPagedAsync(page, size);
        var items = academicYears.Items.Select(AcademicYearDto.FromEntity).ToList();
        return new PagedResult<AcademicYearDto>(items, academicYears.TotalCount, academicYears.Page, academicYears.PageSize);
    }

    public async Task<AcademicYearDto> FindByIdAsync(Guid id)
    {
        var academicYear = await unitOfWork.AcademicYears.FindByIdAsync(id);
        if (academicYear is null)
        {
            throw new AcademicYearNotFoundException($"Academic year with ID {id} was not found.");
        }

        return AcademicYearDto.FromEntity(academicYear);
    }

    public async Task<AcademicYearDto> AddAcademicYearAsync(AcademicYearCreateDto academicYear)
    {
        var entity = AcademicYearCreateDto.ToEntity(academicYear);
        entity = await unitOfWork.AcademicYears.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return AcademicYearDto.FromEntity(entity);
    }

    public async Task<AcademicYearDto> UpdateAcademicYearAsync(AcademicYearUpdateDto academicYear)
    {
        var entity = await unitOfWork.AcademicYears.FindByIdAsync(academicYear.Id);
        if (entity is null)
        {
            throw new AcademicYearNotFoundException($"Academic year with ID {academicYear.Id} was not found.");
        }

        entity.YearFrom = academicYear.YearFrom;
        entity.YearTo = academicYear.YearTo;
        entity.isActive = academicYear.IsActive;
        entity.Name = academicYear.Name;

        entity = await unitOfWork.AcademicYears.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return AcademicYearDto.FromEntity(entity);
    }
}
