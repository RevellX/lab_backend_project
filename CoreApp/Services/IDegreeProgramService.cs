using AppCore.Dto;
using CoreApp.Repositories;

namespace CoreApp.Services;

public interface IDegreeProgramService
{
    Task<PagedResult<DegreeProgramDto>> FindAllDegreeProgramsPaged(int page, int size);
    Task<DegreeProgramDto> FindByIdAsync(Guid id);
    Task<DegreeProgramDto> AddDegreeProgramAsync(DegreeProgramCreateDto degreeProgram);
    Task<DegreeProgramDto> UpdateDegreeProgramAsync(DegreeProgramUpdateDto degreeProgram);
}
