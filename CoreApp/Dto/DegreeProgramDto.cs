using CoreApp.Entities;

namespace AppCore.Dto;

public sealed record DegreeProgramDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Faculty { get; init; } = string.Empty;
    public string DegreeType { get; init; } = string.Empty;
    public int DurationYears { get; init; }
    public int MinEctsForDiploma { get; init; }

    public static DegreeProgramDto FromEntity(DegreeProgram degreeProgram)
    {
        return new DegreeProgramDto
        {
            Id = degreeProgram.Id,
            Code = degreeProgram.Code,
            Name = degreeProgram.Name,
            Faculty = degreeProgram.Faculty,
            DegreeType = degreeProgram.DegreeType.ToString(),
            DurationYears = degreeProgram.DurationYears,
            MinEctsForDiploma = degreeProgram.MinEctsForDiploma
        };
    }
}

public sealed record DegreeProgramCreateDto
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Faculty { get; init; } = string.Empty;
    public string DegreeType { get; init; } = string.Empty;
    public int DurationYears { get; init; }
    public int MinEctsForDiploma { get; init; }

    public static DegreeProgram ToEntity(DegreeProgramCreateDto degreeProgram)
    {
        return new DegreeProgram
        {
            Code = degreeProgram.Code,
            Name = degreeProgram.Name,
            Faculty = degreeProgram.Faculty,
            DegreeType = Enum.Parse<DegreeType>(degreeProgram.DegreeType),
            DurationYears = degreeProgram.DurationYears,
            MinEctsForDiploma = degreeProgram.MinEctsForDiploma
        };
    }
}

public sealed record DegreeProgramUpdateDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Faculty { get; init; } = string.Empty;
    public string DegreeType { get; init; } = string.Empty;
    public int DurationYears { get; init; }
    public int MinEctsForDiploma { get; init; }
}
