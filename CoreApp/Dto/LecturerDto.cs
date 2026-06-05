using AppCore.Dto;
using CoreApp.Dto;
using CoreApp.Entities;

public sealed record LecturerSummaryDto: PersonDto
{
    public Guid Id { get; init; }
    public string Title    { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    
    public static LecturerSummaryDto FromEntity(Lecturer lecturer)
    {
        return new LecturerSummaryDto()
        {
            Id = lecturer.Id,
            FirstName = lecturer.FirstName,
            LastName = lecturer.LastName,
            Email = lecturer.Email,
            Title = lecturer.Title,
            DisplayName = $"{lecturer.FirstName} {lecturer.LastName}"
        };
    }
}

public sealed record LecturerDetailDto: PersonDto
{
    public Guid Id { get; init; }
    public string Title     { get; init; } = string.Empty;
    public string Faculty   { get; init; } = string.Empty;
    public List<CourseDto> TaughtCourses { get; init; } = new();
    
    public static LecturerDetailDto FromEntity(Lecturer lecturer)
    {
        return new LecturerDetailDto()
        {
            Id = lecturer.Id,
            FirstName = lecturer.FirstName,
            LastName = lecturer.LastName,
            Email = lecturer.Email,
            Title = lecturer.Title,
            Faculty = lecturer.Faculty,
            TaughtCourses = lecturer.TaughtCourses.Select(CourseDto.FromEntity).ToList()
        };
    }
}

public sealed record LecturerCreateDto: PersonCreateDto
{
    public string Title      { get; init; } = string.Empty;
    public string Faculty    { get; init; } = string.Empty;

    public static Lecturer ToEntity(LecturerCreateDto lecturer)
    {
        return new Lecturer
        {
            FirstName = lecturer.FirstName,
            LastName = lecturer.LastName,
            NationalId =  lecturer.NationalId,
            Email = lecturer.Email,
            Title = lecturer.Title,
            Faculty = lecturer.Faculty,
        };
    }
}

public sealed record LecturerUpdateDto: PersonDto
{
    public Guid Id { get; init; }
    public string Title     { get; init; } = string.Empty;
    public string Faculty   { get; init; } = string.Empty;

    public static Lecturer ToEntity(LecturerUpdateDto lecturer)
    {
        return new Lecturer
        {
            Id = lecturer.Id,
            FirstName = lecturer.FirstName,
            LastName = lecturer.LastName,
            Email = lecturer.Email,
            Title = lecturer.Title,
            Faculty = lecturer.Faculty,
        };
    } 
}
