using AppCore.Dto;
using CoreApp.Repositories;

namespace CoreApp.Services;

public interface IAcademicYearService
{
    Task<PagedResult<AcademicYearDto>> FindAllAcademicYearsPaged(int page, int size);
    Task<AcademicYearDto> FindByIdAsync(Guid id);
    Task<AcademicYearDto> AddAcademicYearAsync(AcademicYearCreateDto academicYear);
    Task<AcademicYearDto> UpdateAcademicYearAsync(AcademicYearUpdateDto academicYear);
}
