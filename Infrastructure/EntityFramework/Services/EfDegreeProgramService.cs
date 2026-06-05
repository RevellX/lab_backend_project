using AppCore.Dto;
using CoreApp.Entities;
using CoreApp.Exceptions;

namespace Infrastructure.EntityFramework.Services;

using CoreApp.Repositories;
using CoreApp.Services;

public class EfDegreeProgramService(IUniversityUnitOfWork unitOfWork) : IDegreeProgramService
{
    public async Task<PagedResult<DegreeProgramDto>> FindAllDegreeProgramsPaged(int page, int size)
    {
        var degreePrograms = await unitOfWork.DegreePrograms.FindPagedAsync(page, size);
        var items = degreePrograms.Items.Select(DegreeProgramDto.FromEntity).ToList();
        return new PagedResult<DegreeProgramDto>(items, degreePrograms.TotalCount, degreePrograms.Page, degreePrograms.PageSize);
    }

    public async Task<DegreeProgramDto> FindByIdAsync(Guid id)
    {
        var degreeProgram = await unitOfWork.DegreePrograms.FindByIdAsync(id);
        if (degreeProgram is null)
        {
            throw new DegreeProgramNotFoundException($"Degree program with ID {id} was not found.");
        }

        return DegreeProgramDto.FromEntity(degreeProgram);
    }

    public async Task<DegreeProgramDto> AddDegreeProgramAsync(DegreeProgramCreateDto degreeProgram)
    {
        var entity = DegreeProgramCreateDto.ToEntity(degreeProgram);
        entity = await unitOfWork.DegreePrograms.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return DegreeProgramDto.FromEntity(entity);
    }

    public async Task<DegreeProgramDto> UpdateDegreeProgramAsync(DegreeProgramUpdateDto degreeProgram)
    {
        var entity = await unitOfWork.DegreePrograms.FindByIdAsync(degreeProgram.Id);
        if (entity is null)
        {
            throw new DegreeProgramNotFoundException($"Degree program with ID {degreeProgram.Id} was not found.");
        }

        entity.Code = degreeProgram.Code;
        entity.Name = degreeProgram.Name;
        entity.Faculty = degreeProgram.Faculty;
        entity.DegreeType = Enum.Parse<DegreeType>(degreeProgram.DegreeType);
        entity.DurationYears = degreeProgram.DurationYears;
        entity.MinEctsForDiploma = degreeProgram.MinEctsForDiploma;

        entity = await unitOfWork.DegreePrograms.UpdateAsync(entity);
        await unitOfWork.SaveChangesAsync();
        return DegreeProgramDto.FromEntity(entity);
    }
}
