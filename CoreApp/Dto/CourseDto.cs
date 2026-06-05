using CoreApp.Entities;

namespace AppCore.Dto;

public sealed record CourseDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string EctsCredits { get; init; } = string.Empty;
    public string CompletionType { get; init; } = string.Empty;
    public string Semester { get; init; } = string.Empty;
    public Guid? AcademicYearId { get; init; }
    public string AcademicYearName { get; init; } = string.Empty;
    public Guid? DegreeProgramId { get; init; }
    public string DegreeProgramName { get; init; } = string.Empty;
    public List<StudentSummaryDto> Enrollments { get; init; } = new();

    public static CourseDto FromEntity(Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Code = course.Code,
            Name = course.Name,
            EctsCredits = course.EctsCredits,
            CompletionType = course.CompletionType.ToString(),
            Semester = course.Semester.ToString(),
            AcademicYearId = course.AcademicYear?.Id,
            AcademicYearName = course.AcademicYear?.Name ?? string.Empty,
            DegreeProgramId = course.DegreeProgram?.Id,
            DegreeProgramName = course.DegreeProgram?.Name ?? string.Empty,
            Enrollments = course.Enrollments.Select(StudentSummaryDto.FromEntity).ToList()
        };
    }
}

public sealed record CourseCreateDto
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string EctsCredits { get; init; } = string.Empty;
    public string CompletionType { get; init; } = string.Empty;
    public string Semester { get; init; } = string.Empty;
    public Guid? AcademicYearId { get; init; }
    public Guid? DegreeProgramId { get; init; }

    public static Course ToEntity(CourseCreateDto course)
    {
        return new Course
        {
            Code = course.Code,
            Name = course.Name,
            EctsCredits = course.EctsCredits,
            CompletionType = Enum.Parse<CompletionType>(course.CompletionType, ignoreCase: true),
            Semester = Enum.Parse<Semester>(course.Semester, ignoreCase: true),
        };
    }
}

public sealed record CourseUpdateDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string EctsCredits { get; init; } = string.Empty;
    public string CompletionType { get; init; } = string.Empty;
    public string Semester { get; init; } = string.Empty;
    public Guid? AcademicYearId { get; init; }
    public Guid? DegreeProgramId { get; init; }
}
