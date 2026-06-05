using CoreApp.Entities;

namespace AppCore.Dto;

public sealed record AcademicYearDto
{
    public Guid Id { get; init; }
    public int YearFrom { get; init; }
    public int YearTo { get; init; }
    public bool IsActive { get; init; }
    public string Name { get; init; } = string.Empty;

    public static AcademicYearDto FromEntity(AcademicYear academicYear)
    {
        return new AcademicYearDto
        {
            Id = academicYear.Id,
            YearFrom = academicYear.YearFrom,
            YearTo = academicYear.YearTo,
            IsActive = academicYear.isActive,
            Name = academicYear.Name
        };
    }
}

public sealed record AcademicYearCreateDto
{
    public int YearFrom { get; init; }
    public int YearTo { get; init; }
    public bool IsActive { get; init; }
    public string Name { get; init; } = string.Empty;

    public static AcademicYear ToEntity(AcademicYearCreateDto academicYear)
    {
        return new AcademicYear
        {
            YearFrom = academicYear.YearFrom,
            YearTo = academicYear.YearTo,
            isActive = academicYear.IsActive,
            Name = academicYear.Name
        };
    }
}

public sealed record AcademicYearUpdateDto
{
    public Guid Id { get; init; }
    public int YearFrom { get; init; }
    public int YearTo { get; init; }
    public bool IsActive { get; init; }
    public string Name { get; init; } = string.Empty;
}
